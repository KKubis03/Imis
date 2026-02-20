using Imis.Services;

namespace Imis.Workers
{
    public class ExpiredAppointmentStatusWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        public ExpiredAppointmentStatusWorker(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var appointmentService = scope.ServiceProvider.GetRequiredService<AppointmentService>();
                        await appointmentService.UpdateExpiredAppointmentsStatusAsync();
                    }
                }
                catch (Exception ex)
                {
                }

                await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
            }
        }
    }
}
