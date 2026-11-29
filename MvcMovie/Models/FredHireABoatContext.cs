using Microsoft.EntityFrameworkCore;

namespace MvcMovie.Models;

public class FredHireABoatContext : DbContext
{
    public FredHireABoatContext(DbContextOptions<FredHireABoatContext> options)
        : base(options)
    {
    }

    public DbSet<Boat> Boats => Set<Boat>();
    public DbSet<BoatColour> BoatColours => Set<BoatColour>();
    public DbSet<BoatRating> BoatRatings => Set<BoatRating>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CustomerReservation> CustomerReservations => Set<CustomerReservation>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Boat>(entity =>
        {
            entity.ToTable("boat");
            entity.HasKey(boat => boat.Boatid);
            entity.Property(boat => boat.Boatid).HasColumnName("boatid").ValueGeneratedOnAdd();
            entity.Property(boat => boat.Fkcategoryid).HasColumnName("fkcategoryid");
            entity.Property(boat => boat.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
            entity.Property(boat => boat.Fkcolourid).HasColumnName("fkcolourid");
            entity.Property(boat => boat.HourRate).HasColumnName("hour_rate").HasColumnType("float(4,2)");
            entity.Property(boat => boat.DailyRate).HasColumnName("daily_rate").HasColumnType("float(4,2)");

            entity.HasIndex(boat => boat.Fkcategoryid).HasDatabaseName("fkcategoryid");
            entity.HasIndex(boat => boat.Fkcolourid).HasDatabaseName("fkcolourid");

            entity.HasOne(boat => boat.Category)
                .WithMany(category => category.Boats)
                .HasForeignKey(boat => boat.Fkcategoryid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fkcategoryid");
            entity.HasOne(boat => boat.Colour)
                .WithMany(colour => colour.Boats)
                .HasForeignKey(boat => boat.Fkcolourid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fkcolourid");
        });

        modelBuilder.Entity<BoatColour>(entity =>
        {
            entity.ToTable("boat_colour");
            entity.HasKey(colour => colour.Colourid);
            entity.Property(colour => colour.Colourid).HasColumnName("colourid").ValueGeneratedOnAdd();
            entity.Property(colour => colour.Name).HasColumnName("name").HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<BoatRating>(entity =>
        {
            entity.ToTable("boat_rating", table =>
                table.HasCheckConstraint("chk_boat_rating_stars", "`rating` between 1 and 5"));
            entity.HasKey(rating => rating.Ratingid);
            entity.Property(rating => rating.Ratingid).HasColumnName("ratingid").ValueGeneratedNever();
            entity.Property(rating => rating.Fkcustomerid).HasColumnName("fkcustomerid");
            entity.Property(rating => rating.Fkboatid).HasColumnName("fkboatid");
            entity.Property(rating => rating.Rating).HasColumnName("rating");
            entity.Property(rating => rating.Comment).HasColumnName("comment").HasMaxLength(150).IsRequired();

            entity.HasIndex(rating => rating.Fkcustomerid).HasDatabaseName("fk_boat_rating_customer");
            entity.HasIndex(rating => rating.Fkboatid).HasDatabaseName("fk_boat_rating_boat");

            entity.HasOne(rating => rating.Customer)
                .WithMany(customer => customer.BoatRatings)
                .HasForeignKey(rating => rating.Fkcustomerid)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_boat_rating_customer");
            entity.HasOne(rating => rating.Boat)
                .WithMany(boat => boat.BoatRatings)
                .HasForeignKey(rating => rating.Fkboatid)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_boat_rating_boat");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("category");
            entity.HasKey(category => category.Categoryid);
            entity.Property(category => category.Categoryid).HasColumnName("categoryid").ValueGeneratedOnAdd();
            entity.Property(category => category.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<CustomerReservation>(entity =>
        {
            entity.ToTable("cust_reservations");
            entity.HasKey(link => link.ResCustId);
            entity.Property(link => link.ResCustId).HasColumnName("res_cust_id").ValueGeneratedOnAdd();
            entity.Property(link => link.Fkcustomerid).HasColumnName("fkcustomerid");
            entity.Property(link => link.Fkbookingid).HasColumnName("fkbookingid");

            entity.HasIndex(link => link.Fkcustomerid).HasDatabaseName("fkcustomerid");
            entity.HasIndex(link => link.Fkbookingid).HasDatabaseName("fkbookingid");

            entity.HasOne(link => link.Customer)
                .WithMany(customer => customer.Reservations)
                .HasForeignKey(link => link.Fkcustomerid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fkcustomerid");
            entity.HasOne(link => link.Reservation)
                .WithMany(reservation => reservation.Customers)
                .HasForeignKey(link => link.Fkbookingid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fkbookingid");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customer");
            entity.HasKey(customer => customer.Customerid);
            entity.Property(customer => customer.Customerid).HasColumnName("customerid").ValueGeneratedOnAdd();
            entity.Property(customer => customer.Surname).HasColumnName("surname").HasMaxLength(70).IsRequired();
            entity.Property(customer => customer.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
            entity.Property(customer => customer.Address).HasColumnName("address").HasMaxLength(250).IsRequired();
            entity.Property(customer => customer.Telephone).HasColumnName("telephone").HasMaxLength(20).IsRequired();
            entity.Property(customer => customer.Licence).HasColumnName("licence").HasColumnType("tinyint(1)").HasDefaultValue(false);
            entity.Property(customer => customer.Passcode).HasColumnName("passcode").HasColumnType("char(32)").HasMaxLength(32);
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("reservation");
            entity.HasKey(reservation => reservation.Bookingid);
            entity.Property(reservation => reservation.Bookingid).HasColumnName("bookingid").ValueGeneratedOnAdd();
            entity.Property(reservation => reservation.Fkboatid).HasColumnName("fkboatid");
            entity.Property(reservation => reservation.StartDate).HasColumnName("start_date").HasColumnType("datetime");
            entity.Property(reservation => reservation.EndDate).HasColumnName("end_date").HasColumnType("datetime");

            entity.HasIndex(reservation => reservation.Fkboatid).HasDatabaseName("fkboatid");
            entity.HasOne(reservation => reservation.Boat)
                .WithMany(boat => boat.Reservations)
                .HasForeignKey(reservation => reservation.Fkboatid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fkboatid");
        });
    }
}
