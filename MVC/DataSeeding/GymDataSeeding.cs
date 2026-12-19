using MVC.Contexts;
using MVC.Entites;
using Microsoft.EntityFrameworkCore;
using MVC.Entites.Enums;
using Microsoft.Extensions.Logging;

namespace MVC.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedPath, ILogger logger)
        {
            if (dbContext is null) return;

            var now = DateTime.UtcNow;

            if (!await dbContext.Plans.AnyAsync())
            {
                var plans = new List<plan>
                {
                    new plan
                    {
                        Name = "Monthly Basic",
                        Description = "Access to gym floor during standard hours",
                        DurationDays = 30,
                        Price = 800m,
                        IsActive = true
                    },
                    new plan
                    {
                        Name = "Quarterly Pro",
                        Description = "3 months access plus group sessions",
                        DurationDays = 90,
                        Price = 2100m,
                        IsActive = true
                    },
                    new plan
                    {
                        Name = "Annual VIP",
                        Description = "12 months full access with priority booking",
                        DurationDays = 365,
                        Price = 7000m,
                        IsActive = true
                    }
                };

                await dbContext.Plans.AddRangeAsync(plans);
                await dbContext.SaveChangesAsync();
            }

            if (!await dbContext.Trainers.AnyAsync())
            {
                var trainers = new List<Trainer>
                {
                    new Trainer
                    {
                        Name = "Ahmed Hassan",
                        Email = "ahmed.trainer@gym.com",
                        Phone = "01000000011",
                        DateOfBirth = new DateOnly(1992, 5, 14),
                        Gender = Gender.Male,
                        Address = new Address
                        {
                            BuildingNumber = 10,
                            City = "Cairo",
                            Street = "Nasr Road"
                        },
                        HireDate = now.AddMonths(-8),
                        Specialities = default
                    },
                    new Trainer
                    {
                        Name = "Sara Ali",
                        Email = "sara.trainer@gym.com",
                        Phone = "01000000012",
                        DateOfBirth = new DateOnly(1995, 9, 20),
                        Gender = Gender.Female,
                        Address = new Address
                        {
                            BuildingNumber = 12,
                            City = "Cairo",
                            Street = "Maadi Corniche"
                        },
                        HireDate = now.AddMonths(-4),
                        Specialities = default
                    }
                };

                await dbContext.Trainers.AddRangeAsync(trainers);
                await dbContext.SaveChangesAsync();
            }

            if (!await dbContext.Members.AnyAsync())
            {
                var members = new List<Member>
                {
                    new Member
                    {
                        Name = "Omar Khaled",
                        Email = "omar.member@gym.com",
                        Phone = "01000000021",
                        DateOfBirth = new DateOnly(1998, 2, 10),
                        Gender = Gender.Male,
                        Address = new Address
                        {
                            BuildingNumber = 5,
                            City = "Giza",
                            Street = "Dokki Street"
                        },
                        photo = null
                    },
                    new Member
                    {
                        Name = "Nour Mahmoud",
                        Email = "nour.member@gym.com",
                        Phone = "01000000022",
                        DateOfBirth = new DateOnly(2000, 11, 3),
                        Gender = Gender.Female,
                        Address = new Address
                        {
                            BuildingNumber = 8,
                            City = "Giza",
                            Street = "Haram Street"
                        },
                        photo = null
                    }
                };

                await dbContext.Members.AddRangeAsync(members);
                await dbContext.SaveChangesAsync();
            }

            if (!await dbContext.MemberShips.AnyAsync())
            {
                var firstMember = await dbContext.Members.OrderBy(m => m.Id).FirstOrDefaultAsync();
                var secondMember = await dbContext.Members.OrderBy(m => m.Id).Skip(1).FirstOrDefaultAsync();
                var firstPlan = await dbContext.Plans.OrderBy(p => p.Id).FirstOrDefaultAsync();

                if (firstMember is not null && firstPlan is not null)
                {
                    var memberships = new List<MemberShip>
                    {
                        new MemberShip
                        {
                            MemberId = firstMember.Id,
                            PlanId = firstPlan.Id,
                            StartDate = now.AddDays(-10),
                            EndDate = now.AddDays(20)
                        }
                    };

                    if (secondMember is not null)
                    {
                        memberships.Add(new MemberShip
                        {
                            MemberId = secondMember.Id,
                            PlanId = firstPlan.Id,
                            StartDate = now.AddDays(-40),
                            EndDate = now.AddDays(-10)
                        });
                    }

                    await dbContext.MemberShips.AddRangeAsync(memberships);
                    await dbContext.SaveChangesAsync();
                }
            }

            if (!await dbContext.Sessions.AnyAsync())
            {
                var trainer = await dbContext.Trainers.OrderBy(t => t.Id).FirstOrDefaultAsync();
                if (trainer is not null)
                {
                    var sessions = new List<Session>
                    {
                        new Session
                        {
                            Description = "Morning Strength & Conditioning",
                            Capacity = 15,
                            StartDate = now.AddDays(2),
                            EndDate = now.AddDays(2).AddHours(1),
                            TrainerId = trainer.Id
                        },
                        new Session
                        {
                            Description = "Evening HIIT Session",
                            Capacity = 20,
                            StartDate = now.AddHours(-1),
                            EndDate = now.AddHours(1),
                            TrainerId = trainer.Id
                        },
                        new Session
                        {
                            Description = "Core & Mobility",
                            Capacity = 12,
                            StartDate = now.AddDays(-3),
                            EndDate = now.AddDays(-3).AddHours(1),
                            TrainerId = trainer.Id
                        }
                    };

                    await dbContext.Sessions.AddRangeAsync(sessions);
                    await dbContext.SaveChangesAsync();
                }
            }

            logger?.LogInformation("GymDataSeeding completed (seedPath: {SeedPath}).", seedPath);
        }
    }
}
