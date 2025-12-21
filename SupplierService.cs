using ECommerceInventory.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceInventory;

public class SupplierService
{
    private readonly AppDbContext _context;

    public SupplierService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Program.SupplierViewModel>> ListSuppliers()
    {
        return await _context.Suppliers.Select(s => new Program.SupplierViewModel
        {
            Id = s.Id,
            Name = s.Name,
            City = s.City,
            Address = s.Address,
            State = s.State,
            Country = s.Country,
            Email = s.Email,
            Phone = s.Phone,
            PostalCode = s.PostalCode,
            Website =  s.Website,
        } ).ToListAsync();
    }
    
    
    public async Task<Program.SupplierViewModel>? GetSupplier(int id)
    {
        try
        {
            return await _context.Suppliers.Where(s => id == s.Id).Select(s => new Program.SupplierViewModel
            {
                Id = s.Id,
                Name = s.Name,
                City = s.City,
                Address = s.Address,
                State = s.State,
                Country = s.Country,
                Email = s.Email,
                Phone = s.Phone,
                PostalCode = s.PostalCode,
                Website =  s.Website,
            }).SingleAsync();
        }
        catch (Exception e)
        {
           return null;
        }
    }
    
    public async Task<int> AddSupplier(Program.CreateSupplierCommand cmd)
    {
        var creationDate = DateTime.UtcNow;
        var supplier = new Supplier()
        {
            Name = cmd.Name,
            City = cmd.City,
            Address = cmd.Address,
            State = cmd.State,
            Country = cmd.Country,
            Email = cmd.Email,
            Phone = cmd.Phone,
            PostalCode = cmd.PostalCode,
            Website =  cmd.Website,
        };

        _context.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier.Id;
    }

    public async Task<Supplier> UpdateSupplier(Program.SupplierViewModel cmd)
    {
        var supplier = await _context.Suppliers.FindAsync(cmd.Id);
        if (supplier is null)
            throw new Exception("Supplier not found");
        UpdateSupplier(supplier, cmd);
        _context.Update(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    private void UpdateSupplier(Supplier s, Program.SupplierViewModel cmd)
    {
        s.Name = cmd.Name;
        s.City = cmd.City;
        s.Address = cmd.Address;
        s.State = cmd.State;
        s.Country = cmd.Country;
        s.Email = cmd.Email;
        s.Phone = cmd.Phone;
        s.PostalCode = cmd.PostalCode;
        s.Website = cmd.Website;
    }

    public async Task DeleteSupplier(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is null)
            throw new Exception("Supplier not found");
        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
    }
}