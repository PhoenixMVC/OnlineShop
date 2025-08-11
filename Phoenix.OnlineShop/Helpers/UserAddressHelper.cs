using Microsoft.EntityFrameworkCore;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.WebSite.Address;

public static class UserAddressHelper
{
    public static async Task<List<MyAddress>> GetUserAddressesAsync(IRepository<UserAddress> addressRepo,int userId)
    {
        return await addressRepo.TableNoTracking
            .Include(u => u.City)
            .ThenInclude(c => c.Province)
            .Where(u => u.UserId == userId)
            .Select(x => new MyAddress
            {
                Id = x.Id,
                Name = x.FirstName + " " + x.LastName,
                Mobile = x.Mobile,
                Phone = x.Phone,
                ZipCode = x.ZipCode,
                CountiuedAddress = x.CountiuedAddress,
                CityId = x.CityId,
                CityName = x.City.Name,
                ProvinceId = x.City.ProvinceId,
                ProvinceName = x.City.Province.Name
            })
            .ToListAsync();
    }

    public static async Task<List<object>> GetProvincesAsync(IRepository<Province> provinceRepo)
    {
        return await provinceRepo.TableNoTracking
            .OrderBy(p => p.Name)
            .Select(p => new
            {
                p.Id,
                p.Name
            })
            .Cast<object>() // چون anonymous type هست، باید cast کنیم برای برگردوندن
            .ToListAsync();
    }

    public static UserAddress ToEntity(this AddAddress model, int userId)
    {
        return new UserAddress
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Mobile = model.Mobile,
            ZipCode = model.ZipCode,
            CountiuedAddress = model.CountiuedAddress,
            CityId = model.CityId,
            UserId = userId
        };
    }
}
