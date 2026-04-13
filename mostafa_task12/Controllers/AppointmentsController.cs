using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class AppointmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AppointmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Create(int doctorId)
    {
        ViewBag.DoctorId = doctorId;
        ViewBag.TimeSlots = GenerateSlots();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Appointment appointment)
    {
        if (appointment.Date.DayOfWeek == DayOfWeek.Friday ||
            appointment.Date.DayOfWeek == DayOfWeek.Saturday)
        {
            ModelState.AddModelError("", "Only Sunday to Thursday allowed");
        }

        bool exists = await _context.Appointments.AnyAsync(a =>
            a.DoctorId == appointment.DoctorId &&
            a.Date.Date == appointment.Date.Date &&
            a.Time == appointment.Time);

        if (exists)
        {
            ModelState.AddModelError("", "Time already booked");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.TimeSlots = GenerateSlots();
            return View(appointment);
        }

        _context.Add(appointment);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Index()
    {
        var data = await _context.Appointments
            .Include(a => a.Doctor)
            .ToListAsync();

        return View(data);
    }

    private List<TimeSpan> GenerateSlots()
    {
        var list = new List<TimeSpan>();
        var start = new TimeSpan(9, 0, 0);

        for (int i = 0; i <= 15; i++)
        {
            list.Add(start.Add(TimeSpan.FromMinutes(30 * i)));
        }

        return list;
    }
}