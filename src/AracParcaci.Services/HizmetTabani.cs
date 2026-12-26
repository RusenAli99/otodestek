using AracParcaci.Data;
using AracParcaci.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracParcaci.Services;

public abstract class HizmetTabani
{
    private readonly IDbContextFactory<AppDbContext> _fabrika;

    protected HizmetTabani(IDbContextFactory<AppDbContext> fabrika)
    {
        _fabrika = fabrika;
    }

    protected T Calistir<T>(Func<AppDbContext, T> islem)
    {
        try
        {
            using var db = _fabrika.CreateDbContext();
            return islem(db);
        }
        catch (DomainException)
        {
            throw;
        }
        catch (DbUpdateException ex)
        {
            throw new DomainException("Veritabanı kaydı tamamlanamadı. Benzersiz bir alan mükerrer olabilir.", ex);
        }
        catch (Exception ex)
        {
            throw new DomainException("İşlem sırasında beklenmeyen bir hata oluştu.", ex);
        }
    }

    protected void Calistir(Action<AppDbContext> islem)
    {
        Calistir(db =>
        {
            islem(db);
            return 0;
        });
    }
}
