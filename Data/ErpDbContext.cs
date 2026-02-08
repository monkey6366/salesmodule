using Microsoft.EntityFrameworkCore;

namespace aidata.Data;

/// <summary>
/// ERP 資料庫 context，使用 PostgreSQL。
/// </summary>
public class ErpDbContext : DbContext
{
    public ErpDbContext(DbContextOptions<ErpDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // 實體設定與關聯在此或透過 IEntityTypeConfiguration 註冊
    }
}
