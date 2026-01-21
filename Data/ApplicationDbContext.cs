using AgroTechShop.Models;
using Microsoft.EntityFrameworkCore;

namespace AgroTechShop.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Machine> Machines { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка модели Machine
            modelBuilder.Entity<Machine>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
                entity.Property(e => e.Year).IsRequired();

                // Добавляем начальные данные
                entity.HasData(GetSeedMachines());
            });

            // Настройка модели CartItem
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SessionId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UserId).HasMaxLength(450);

                // Индекс для быстрого поиска корзины пользователя
                entity.HasIndex(e => new { e.SessionId, e.MachineId }).IsUnique();
                entity.HasIndex(e => e.UserId);
            });

            // Настройка модели Order
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(20);
                entity.HasIndex(e => e.OrderNumber).IsUnique();
                entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CustomerEmail).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CustomerPhone).IsRequired().HasMaxLength(20);
                entity.Property(e => e.DeliveryAddress).HasMaxLength(500);
                entity.Property(e => e.Notes).HasMaxLength(1000);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            });

            // Настройка модели OrderItem
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            });
        }

        private static Machine[] GetSeedMachines()
        {
            return new[]
            {
                new Machine
                {
                    Id = 1,
                    Name = "Трактор Беларус 82.1",
                    Description = "Мощный трактор для различных работ",
                    Price = 2500000,
                    Category = "Трактор",
                    ImageUrl = "/images/tractor1.jpg",
                    InStock = true,
                    Year = 2023,
                    CreatedDate = DateTime.Now
                },
                new Machine
                {
                    Id = 2,
                    Name = "Комбайн Акрос 550",
                    Description = "Зерноуборочный комбайн",
                    Price = 15000000,
                    Category = "Комбайн",
                    ImageUrl = "/images/combine.jpg",
                    InStock = true,
                    Year = 2022,
                    CreatedDate = DateTime.Now
                },
                new Machine
                {
                    Id = 3,
                    Name = "Культиватор КПМ-4",
                    Description = "Для обработки почвы",
                    Price = 350000,
                    Category = "Навесное оборудование",
                    ImageUrl = "/images/cultivator.jpg",
                    InStock = false,
                    Year = 2024,
                    CreatedDate = DateTime.Now
                },
                new Machine
                {
                    Id = 4,
                    Name = "Трактор John Deere 8335R",
                    Description = "Американский трактор премиум-класса",
                    Price = 18500000,
                    Category = "Трактор",
                    ImageUrl = "/images/john_deere.jpg",
                    InStock = true,
                    Year = 2023,
                    CreatedDate = DateTime.Now
                },
                new Machine
                {
                    Id = 5,
                    Name = "Посевной комплекс Amazone",
                    Description = "Точный высев семян",
                    Price = 7500000,
                    Category = "Посевная техника",
                    ImageUrl = "/images/seeder.jpg",
                    InStock = true,
                    Year = 2024,
                    CreatedDate = DateTime.Now
                }
            };
        }
    }
}