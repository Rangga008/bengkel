using System;
using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel
{
    /// <summary>
    /// Utility untuk create/update user pertama kali
    /// </summary>
    public class UserSeeder
    {
        public static bool SeedDefaultUsers()
        {
            try
            {
                var userRepo = new UserRepository();

                // Hash password "admin123"
                string passwordHash = PasswordHelper.HashPassword("admin123");

                int successCount = 0;

                // Admin
                try
                {
                    var admin = new User
                    {
                        Username = "admin",
                        PasswordHash = passwordHash,
                        Role = UserRole.Admin,
                        NamaLengkap = "Administrator",
                        IsActive = true,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now
                    };
                    if (userRepo.Insert(admin))
                    {
                        successCount++;
                        Logger.LogInfo("User 'admin' created successfully");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogWarning($"User 'admin' already exists or error: {ex.Message}");
                }

                // Kasir
                try
                {
                    var kasir = new User
                    {
                        Username = "kasir",
                        PasswordHash = passwordHash,
                        Role = UserRole.Kasir,
                        NamaLengkap = "Kasir 1",
                        IsActive = true,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now
                    };
                    if (userRepo.Insert(kasir))
                    {
                        successCount++;
                        Logger.LogInfo("User 'kasir' created successfully");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogWarning($"User 'kasir' already exists or error: {ex.Message}");
                }

                // Owner
                try
                {
                    var owner = new User
                    {
                        Username = "owner",
                        PasswordHash = passwordHash,
                        Role = UserRole.Owner,
                        NamaLengkap = "Pemilik",
                        IsActive = true,
                        IsDeleted = false,
                        CreatedAt = DateTime.Now
                    };
                    if (userRepo.Insert(owner))
                    {
                        successCount++;
                        Logger.LogInfo("User 'owner' created successfully");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogWarning($"User 'owner' already exists or error: {ex.Message}");
                }

                Logger.LogInfo($"Seeded {successCount} default users");
                return successCount > 0;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error seeding users", ex);
                return false;
            }
        }
    }
}
