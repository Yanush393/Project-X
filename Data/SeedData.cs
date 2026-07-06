using AutoMors.Models;
using Microsoft.AspNetCore.Identity;

namespace AutoMors.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db, UserManager<User> userManager, RoleManager<ApplicationRole> roleManager)
    {
        if (!db.Roles.Any())
        {
            var roles = new[]
            {
                new ApplicationRole { Name = "Admin", Description = "Администратор" },
                new ApplicationRole { Name = "Manager", Description = "Менеджер" },
                new ApplicationRole { Name = "Client", Description = "Клиент" }
            };
            foreach (var r in roles)
                await roleManager.CreateAsync(r);
        }

        if (!db.Users.Any())
        {
            var admin = new User
            {
                UserName = "admin@automors.ru",
                Email = "admin@automors.ru",
                FullName = "Александр Волков",
                EmailConfirmed = true,
                PhoneNumber = "+7(999)100-00-01",
                RegistrationDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");

            var manager = new User
            {
                UserName = "manager@automors.ru",
                Email = "manager@automors.ru",
                FullName = "Елена Петрова",
                EmailConfirmed = true,
                PhoneNumber = "+7(999)200-00-02",
                RegistrationDate = new DateTime(2024, 3, 10, 0, 0, 0, DateTimeKind.Utc)
            };
            await userManager.CreateAsync(manager, "Manager123!");
            await userManager.AddToRoleAsync(manager, "Manager");

            var client = new User
            {
                UserName = "client@automors.ru",
                Email = "client@automors.ru",
                FullName = "Дмитрий Сидоров",
                EmailConfirmed = true,
                PhoneNumber = "+7(999)300-00-03",
                RegistrationDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
            };
            await userManager.CreateAsync(client, "Client123!");
            await userManager.AddToRoleAsync(client, "Client");
        }

        if (!db.Cars.Any())
        {
            var cars = new List<Car>
            {
                new Car
                {
                    Brand = "BMW", Model = "X5", Year = 2024, Price = 235000,
                    Engine = "3.0L Twin-Turbo I6", Power = 340, Torque = 450,
                    Transmission = "Автомат (8 ступ.)", DriveType = "Полный",
                    BodyType = "Внедорожник", Color = "Чёрный металлик", Mileage = 0,
                    Doors = 5, Seats = 5, Acceleration = 5.5m, MaxSpeed = 250,
                    FuelConsumption = 9.1m, Description = "Спортивный премиум-внедорожник BMW X5 xDrive40i с рядным 6-цилиндровым мотором. Мощность 340 л.с., разгон до 100 за 5.5 с. Полный привод xDrive, пневмоподвеска, пакет M Sport.",
                    ImageUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = true, AddedDate = DateTime.UtcNow
                },
                new Car
                {
                    Brand = "Mercedes-Benz", Model = "S-Class", Year = 2024, Price = 420000,
                    Engine = "4.0L V8 Biturbo", Power = 496, Torque = 700,
                    Transmission = "Автомат (9 ступ.)", DriveType = "Полный",
                    BodyType = "Седан", Color = "Белый перламутр", Mileage = 0,
                    Doors = 4, Seats = 5, Acceleration = 4.4m, MaxSpeed = 250,
                    FuelConsumption = 11.3m, Description = "Флагман Mercedes-Benz S-Class AMG Line. Двигатель V8 496 л.с., разгон 4.4 с. Пневмоподвеска AIRMATIC, мультимедиа MBUX с ИИ, массаж салона, панорамная крыша.",
                    ImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = true, AddedDate = DateTime.UtcNow
                },
                new Car
                {
                    Brand = "Porsche", Model = "911 Carrera", Year = 2024, Price = 490000,
                    Engine = "3.0L Twin-Turbo Flat-6", Power = 385, Torque = 450,
                    Transmission = "ПDK (8 ступ.)", DriveType = "Задний",
                    BodyType = "Купе", Color = "Грифтон металлик", Mileage = 0,
                    Doors = 2, Seats = 4, Acceleration = 4.0m, MaxSpeed = 293,
                    FuelConsumption = 8.7m, Description = "Легендарный Porsche 911 Carrera 992. Оппозитный 6-цилиндровый турбодвигатель 385 л.с., коробка PDK, адаптивные амортизators PASM, спортивный выхлоп.",
                    ImageUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = true, AddedDate = DateTime.UtcNow
                },
                new Car
                {
                    Brand = "Audi", Model = "RS e-tron GT", Year = 2024, Price = 410000,
                    Engine = "Электро 2 мотора", Power = 646, Torque = 830,
                    Transmission = "Одноступенчатый", DriveType = "Полный",
                    BodyType = "Седан", Color = "Daytona Grey", Mileage = 0,
                    Doors = 4, Seats = 5, Acceleration = 3.3m, MaxSpeed = 250,
                    FuelConsumption = 18.7m, Description = "Электрический спортседан Audi RS e-tron GT. Два электромотора, 646 л.с., разгон 3.3 с. Запас хода 488 км, быстрая зарядка до 80% за 22 мин.",
                    ImageUrl = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = true, AddedDate = DateTime.UtcNow
                },
                new Car
                {
                    Brand = "Range Rover", Model = "Sport", Year = 2024, Price = 360000,
                    Engine = "4.4L V8 Twin-Turbo", Power = 530, Torque = 750,
                    Transmission = "Автомат (8 ступ.)", DriveType = "Полный",
                    BodyType = "Внедорожник", Color = "Eiger Grey", Mileage = 0,
                    Doors = 5, Seats = 5, Acceleration = 4.3m, MaxSpeed = 264,
                    FuelConsumption = 11.8m, Description = "Range Rover Sport P530 — мощнейшая версия. V8 Twin-Turbo 530 л.с., пневмоподвеска, система Terrain Response 2, активный стабилизатор крена.",
                    ImageUrl = "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = true, AddedDate = DateTime.UtcNow
                },
                new Car
                {
                    Brand = "BMW", Model = "M4 Competition", Year = 2023, Price = 290000,
                    Engine = "3.0L Twin-Turbo I6", Power = 510, Torque = 650,
                    Transmission = "МКПП (6 ступ.)", DriveType = "Задний",
                    BodyType = "Купе", Color = "Isle of Man Green", Mileage = 12500,
                    Doors = 2, Seats = 4, Acceleration = 3.9m, MaxSpeed = 290,
                    FuelConsumption = 10.1m, Description = "BMW M4 Competition с механической коробкой — чистое удовольствие от вождения. Рядная шестёрка 510 л.с., задний привод, блокировка дифференциала M Active.",
                    ImageUrl = "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = false, AddedDate = DateTime.UtcNow
                },
                new Car
                {
                    Brand = "Lamborghini", Model = "Huracán", Year = 2023, Price = 870000,
                    Engine = "5.2L V10", Power = 640, Torque = 600,
                    Transmission = "Робот (7 ступ.)", DriveType = "Полный",
                    BodyType = "Купе", Color = "Verde Mantis", Mileage = 5200,
                    Doors = 2, Seats = 2, Acceleration = 2.9m, MaxSpeed = 325,
                    FuelConsumption = 14.9m, Description = "Lamborghini Huracán EVO AWD. Атмосферный V10 640 л.с., разгон 2.9 с. Аэродинамика активная ALA 2.0,碳陶 тормоза, полный привод Haldex.",
                    ImageUrl = "https://images.unsplash.com/photo-1544636331-e26879cd4d9b?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = false, AddedDate = DateTime.UtcNow
                },
                new Car
                {
                    Brand = "Tesla", Model = "Model S Plaid", Year = 2024, Price = 310000,
                    Engine = "Электро 3 мотора", Power = 1020, Torque = 1420,
                    Transmission = "Одноступенчатый", DriveType = "Полный",
                    BodyType = "Седан", Color = "Чёрный", Mileage = 0,
                    Doors = 4, Seats = 5, Acceleration = 2.1m, MaxSpeed = 322,
                    FuelConsumption = 17.8m, Description = "Tesla Model S Plaid — самый быстрый серийный электромобиль. Три мотора, 1020 л.с., разгон 2.1 с до 100 км/ч. Запас хода 600 км, Autopilot.",
                    ImageUrl = "https://images.unsplash.com/photo-1560958089-b8a1929cea89?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = true, AddedDate = DateTime.UtcNow
                },
                new Car
                {
                    Brand = "Mercedes-Benz", Model = "AMG GT", Year = 2023, Price = 560000,
                    Engine = "4.0L V8 Biturbo", Power = 585, Torque = 800,
                    Transmission = "Робот (9 ступ.)", DriveType = "Задний",
                    BodyType = "Купе", Color = "Magno Grey", Mileage = 8000,
                    Doors = 2, Seats = 2, Acceleration = 3.2m, MaxSpeed = 318,
                    FuelConsumption = 12.3m, Description = "Mercedes-AMG GT Black Series — трековый монстр для улиц. V8 Biturbo 585 л.с., карбоновое крыло, активная аэродинамика, керамические тормоза.",
                    ImageUrl = "https://images.unsplash.com/photo-1621135802920-133df287f89c?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = false, AddedDate = DateTime.UtcNow
                },
                new Car
                {
                    Brand = "Porsche", Model = "Cayenne", Year = 2024, Price = 340000,
                    Engine = "4.0L V8 Twin-Turbo", Power = 460, Torque = 620,
                    Transmission = "Автомат (8 ступ.)", DriveType = "Полный",
                    BodyType = "Внедорожник", Color = "Cricket Ball", Mileage = 0,
                    Doors = 5, Seats = 5, Acceleration = 4.1m, MaxSpeed = 286,
                    FuelConsumption = 10.8m, Description = "Porsche Cayenne GTS — спортивный внедорожник. V8 Twin-Turbo 460 л.с., заниженная подвеска, спортивный выхлеп, тормоза PCCB опционально.",
                    ImageUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=800&h=500&fit=crop",
                    IsAvailable = true, IsNew = true, AddedDate = DateTime.UtcNow
                }
            };
            db.Cars.AddRange(cars);
            await db.SaveChangesAsync();
        }
    }
}
