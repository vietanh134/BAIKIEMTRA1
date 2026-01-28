using Microsoft.EntityFrameworkCore;
using DPS.Data;
using DPS.Models;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var connStr = config.GetConnectionString("DefaultConnection");
Console.WriteLine($"Conn: {connStr}");

var options = new DbContextOptionsBuilder<DPSContext>()
    .UseSqlServer(connStr)
    .Build();

using (var context = new DPSContext(options))
{
    try
    {
        Console.WriteLine("Testing SaveChanges...");
        var member = new Member
        {
            FullName = "Direct Insert Test",
            Email = "direct@test.com",
            PanicLevel = 40,
            Role = "Member"
        };
        context.Members.Add(member);
        var saved = context.SaveChanges();
        Console.WriteLine($"SaveChanges returned: {saved}, Member ID: {member.Id}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        Console.WriteLine($"InnerEx: {ex.InnerException?.Message}");
    }
}
