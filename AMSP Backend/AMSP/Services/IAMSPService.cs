using AMSP.AMSP.Model;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;

namespace AMSP.AMSP.Services
{
    public interface IAMSPService
    {
        Task<string> Add(Appointment Record);
        Task<string> Update(Appointment Record);
        Task<string> Delete(int id);
        Task<Appointment> GetById(int id);
        Task<IEnumerable<Appointment>> GetAll();
  }

    public class AMSPService : IAMSPService
    {
        private readonly DataContext? _Context;
        public AMSPService(DataContext context)
        {
            _Context = context;
        }
        public async Task<string> Add(Appointment Record)
        {
            try
            {
                var hasConflict = _Context!.appointment!
                    .Any(x => x.DoctorName == Record.DoctorName &&
                              Record.StartTime < x.EndTime && Record.EndTime > x.StartTime);

                if (hasConflict)
                {
                    throw new InvalidOperationException("The doctor already has an appointment during the selected time.");
                }

                _Context!.appointment!.Add(Record);
                _Context.SaveChanges();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return Record.Id.ToString();
        }

        public async Task<string> Delete(int id)
        {
            try
            {
                var appointment = await _Context!.appointment.FindAsync(id);
                if (appointment == null)
                    return "Not Found";

                _Context.appointment.Remove(appointment);
                await _Context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return "Deleted Successfully";
        }

    public async  Task<IEnumerable<Appointment>> GetAll()
    {
      return  _Context!.appointment.ToList();
    }

    public async Task<Appointment> GetById(int id)
        {
            try
            {
                var appointment = await _Context!.appointment.FindAsync(id);
                return appointment!;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<string> Update(Appointment record)
        {
            try
            {
                // Retrieve existing appointment
                var appointment = _Context!.appointment!.FirstOrDefault(e => e.Id == record.Id);

                if (appointment == null)
                {
                    throw new InvalidOperationException("Appointment not found.");
                }

                var hasConflict = _Context!.appointment!
                    .Any(x => x.DoctorName == record.DoctorName &&
                              record.StartTime < x.EndTime && record.EndTime > x.StartTime);

                if (hasConflict)
                {
                    throw new InvalidOperationException("The doctor already has another appointment during the selected time.");
                }

                // Update the appointment
                appointment.PatientName = record.PatientName;
                appointment.StartTime = record.StartTime;
                appointment.EndTime = record.EndTime;
                appointment.DoctorName = record.DoctorName;

                await _Context.SaveChangesAsync();

                return "Success";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

    }
}
