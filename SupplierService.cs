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
        return await _context.Suppliers.Select(s => BindToViewmodel(s)).ToListAsync();
    }
    
    
    public async Task<Program.SupplierViewModel>? GetSupplier(int id)
    {
        try
        {
            return await _context.Suppliers
                .Where(s => id == s.Id)
                .Select(s => BindToViewmodel(s))
                .SingleAsync();
        }
        catch (Exception e)
        {
           return null;
        }
    }
    
    public async Task<int> AddSupplier(Program.CreateSupplierCommand cmd)
    {
        var creationDate = DateTime.UtcNow;
        var supplier = BindToSupplier(cmd);

        _context.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier.Id;
    }

    public async Task<Supplier> UpdateSupplier(Program.SupplierViewModel vm)
    {
        var supplier = await _context.Suppliers.FindAsync(vm.Id);
        if (supplier is null)
            throw new Exception("Supplier not found");
        UpdateSupplier(supplier, vm);
        _context.Update(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    private void UpdateSupplier(Supplier s, Program.SupplierViewModel vm)
    {
        s.Name = vm.Name;
        s.City = vm.City;
        s.Address = vm.Address;
        s.State = vm.State;
        s.Country = vm.Country;
        s.Email = vm.Email;
        s.Phone = vm.Phone;
        s.PostalCode = vm.PostalCode;
        s.Website = vm.Website;
    }

    private static Program.SupplierViewModel BindToViewmodel(Supplier supplier) => new Program.SupplierViewModel()
    {
        Id = supplier.Id,
        Name = supplier.Name,
        City = supplier.City,
        Address = supplier.Address,
        State = supplier.State,
        Country = supplier.Country,
        Email = supplier.Email,
        Phone = supplier.Phone,
        PostalCode = supplier.PostalCode,
        Website = supplier.Website
    };

    private static Supplier BindToSupplier(Program.CreateSupplierCommand cmd) => new Supplier()
    {
        Name = cmd.Name,
        City = cmd.City,
        Address = cmd.Address,
        State = cmd.State,
        Country = cmd.Country,
        Email = cmd.Email,
        Phone = cmd.Phone,
        PostalCode = cmd.PostalCode,
        Website = cmd.Website
    };

    public async Task DeleteSupplier(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is null)
            throw new Exception("Supplier not found");
        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
    }
}