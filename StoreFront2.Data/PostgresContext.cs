using Microsoft.EntityFrameworkCore;
using StoreFront2.Data.Entities;

namespace StoreFront2.Data;

public partial class PostgresContext : DbContext
{
	public PostgresContext()
	{
	}

	public PostgresContext(DbContextOptions<PostgresContext> options) : base(options)
	{
	}

	public virtual DbSet<Customer> Customers { get; set; }

	public virtual DbSet<Order> Orders { get; set; }

	public virtual DbSet<Orderproduct> Orderproducts { get; set; }

	public virtual DbSet<Product> Products { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Customer>(entity =>
		{
			entity.HasKey(e => e.Id).HasName("customers_pkey");

			entity.ToTable("customers", "store");

			entity.Property(e => e.Id).HasColumnName("id");
			entity.Property(e => e.Addressline1)
				.HasMaxLength(30)
				.HasColumnName("addressline1");
			entity.Property(e => e.Addressline2)
				.HasMaxLength(30)
				.HasColumnName("addressline2");
			entity.Property(e => e.Addressline3)
				.HasMaxLength(30)
				.HasColumnName("addressline3");
			entity.Property(e => e.Country)
				.HasMaxLength(30)
				.HasColumnName("country");
			entity.Property(e => e.Dateofbirth)
				.HasColumnType("timestamp without time zone")
				.HasColumnName("dateofbirth");
			entity.Property(e => e.Email)
				.HasMaxLength(60)
				.HasColumnName("email");
			entity.Property(e => e.Firstname)
				.HasMaxLength(30)
				.HasColumnName("firstname");
			entity.Property(e => e.Lastname)
				.HasMaxLength(30)
				.HasColumnName("lastname");
			entity.Property(e => e.Tin)
				.HasMaxLength(20)
				.HasColumnName("tin");
		});

		modelBuilder.Entity<Order>(entity =>
		{
			entity.HasKey(e => e.Id).HasName("orders_pkey");

			entity.ToTable("orders", "store");

			entity.Property(e => e.Id).HasColumnName("id");
			entity.Property(e => e.Createdonutc)
				.HasDefaultValueSql("CURRENT_TIMESTAMP")
				.HasColumnType("timestamp without time zone")
				.HasColumnName("createdonutc");
			entity.Property(e => e.Customerid).HasColumnName("customerid");

			entity.HasOne(d => d.Customer).WithMany(p => p.Orders)
				.HasForeignKey(d => d.Customerid)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("fk_orders_customers");
		});

		modelBuilder.Entity<Orderproduct>(entity =>
		{
			entity.HasKey(e => e.Id).HasName("orderproducts_pkey");

			entity.ToTable("orderproducts", "store");

			entity.Property(e => e.Id).HasColumnName("id");
			entity.Property(e => e.Name)
				.HasMaxLength(50)
				.HasColumnName("name");
			entity.Property(e => e.Orderid).HasColumnName("orderid");
			entity.Property(e => e.Price)
				.HasPrecision(6, 2)
				.HasColumnName("price");
			entity.Property(e => e.Productid).HasColumnName("productid");
			entity.Property(e => e.Quantity).HasColumnName("quantity");

			entity.HasOne(d => d.Order).WithMany(p => p.Orderproducts)
				.HasForeignKey(d => d.Orderid)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("fk_orderproducts_order");

			entity.HasOne(d => d.Product).WithMany(p => p.Orderproducts)
				.HasForeignKey(d => d.Productid)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("fk_orderproducts_product");
		});

		modelBuilder.Entity<Product>(entity =>
		{
			entity.HasKey(e => e.Id).HasName("products_pkey");

			entity.ToTable("products", "store");

			entity.HasIndex(e => e.Name, "uk_products").IsUnique();

			entity.Property(e => e.Id).HasColumnName("id");
			entity.Property(e => e.Agerating).HasColumnName("agerating");
			entity.Property(e => e.Description)
				.HasMaxLength(200)
				.HasColumnName("description");
			entity.Property(e => e.Name)
				.HasMaxLength(50)
				.HasColumnName("name");
			entity.Property(e => e.Price)
				.HasPrecision(6, 2)
				.HasColumnName("price");
			entity.Property(e => e.Stockcount)
				.HasDefaultValue(0)
				.HasColumnName("stockcount");
		});

		OnModelCreatingPartial(modelBuilder);
	}

	partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
