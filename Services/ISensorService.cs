using DashboardData.Models;
using Microsoft.EntityFrameworkCore;
namespace DashboardData.Services
{
    public interface ISensorService
    {


        Task<List<SensorData>> GetSensorsAsync();
        Task AddSensorAsync(SensorData sensorData);
    }

    public class SensorService : ISensorService
    {

        private readonly AppDbContext _context;

        public SensorService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<SensorData>> GetSensorsAsync()
        {
            // EF Core translates Include into a SQL JOIN to the Location table
            return await _context.Sensors
                .Include(s => s.Location)
                .ToListAsync();
        }
        public async Task AddSensorAsync(SensorData sensor)
        {
            // 1. Prepare the addition in memory
            _context.Sensors.Add(sensor);

            // 2. Validate the transaction (Generates the SQL INSERT INTO)
            await _context.SaveChangesAsync();
        }
    }
}
