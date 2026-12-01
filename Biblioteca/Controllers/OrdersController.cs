
using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class OrdersController : Controller
{
    private readonly LibraryContext _context;

    public OrdersController(LibraryContext context)
    {
        _context = context;
    }

    // GET: ORDERS
    public async Task<IActionResult> Index(int? customerId)
    {
        ViewData["CustomerId"] = new SelectList(_context.Customer.OrderBy(c => c.Name), "CustomerID", "Name", customerId);

        var orders = _context.Order
            .Include(o => o.Book)
            .Include(o => o.Customer)
            .AsQueryable();

        if (customerId.HasValue)
        {
            orders = orders.Where(o => o.CustomerID == customerId.Value);
        }

        orders = orders.OrderByDescending(o => o.OrderDate);

        return View(await orders.ToListAsync());
    }

    // GET: ORDERS/Details/5
    public async Task<IActionResult> Details(int? orderid)
    {
        if (orderid == null)
        {
            return NotFound();
        }

        var order = await _context.Order
            .FirstOrDefaultAsync(m => m.OrderID == orderid);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // GET: ORDERS/Create
    public IActionResult Create()
    {
        ViewData["BookID"] = new SelectList(_context.Book.OrderBy(b => b.Title), "ID", "Title");
        ViewData["CustomerID"] = new SelectList(_context.Customer.OrderBy(c => c.Name), "CustomerID", "Name");
        return View(new Order { OrderDate = DateTime.Today });
    }

    // POST: Orders/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CustomerID,BookID,OrderDate")] Order order)
    {
        if (ModelState.IsValid)
        {
            _context.Add(order);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["BookID"] = new SelectList(_context.Book.OrderBy(b => b.Title), "ID", "Title", order.BookID);
        ViewData["CustomerID"] = new SelectList(_context.Customer.OrderBy(c => c.Name), "CustomerID", "Name", order.CustomerID);
        return View(order);
    }
    // GET: ORDERS/Edit/5
    public async Task<IActionResult> Edit(int? orderid)
    {
        if (orderid == null)
        {
            return NotFound();
        }

        var order = await _context.Order.FindAsync(orderid);
        if (order == null)
        {
            return NotFound();
        }
        return View(order);
    }

    // POST: Orders/Edit/5
    [HttpPost, ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int? id)
    {
        if (id == null) return NotFound();

        var orderToUpdate = await _context.Order.FirstOrDefaultAsync(o => o.OrderID == id);
        if (orderToUpdate == null) return NotFound();

        if (await TryUpdateModelAsync<Order>(
            orderToUpdate,
            "",
            o => o.CustomerID, o => o.BookID, o => o.OrderDate))
        {
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["BookID"] = new SelectList(_context.Book.OrderBy(b => b.Title), "ID", "Title", orderToUpdate.BookID);
        ViewData["CustomerID"] = new SelectList(_context.Customer.OrderBy(c => c.Name), "CustomerID", "Name", orderToUpdate.CustomerID);
        return View(orderToUpdate);
    }
    // GET: ORDERS/Delete/5
    public async Task<IActionResult> Delete(int? orderid)
    {
        if (orderid == null)
        {
            return NotFound();
        }

        var order = await _context.Order
            .FirstOrDefaultAsync(m => m.OrderID == orderid);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // POST: ORDERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? orderid)
    {
        var order = await _context.Order.FindAsync(orderid);
        if (order != null)
        {
            _context.Order.Remove(order);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool OrderExists(int? orderid)
    {
        return _context.Order.Any(e => e.OrderID == orderid);
    }
}
