using SchoolManagement.DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

public class PeriodDto
{
    public int PeriodId { get; set; }
    public byte PeriodNumber { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    public static Expression<Func<Period, PeriodDto>> Projection => p => new PeriodDto
    {
        PeriodId = p.PeriodId,
        PeriodNumber = p.PeriodNumber,
        StartTime = p.StartTime,
        EndTime = p.EndTime
    };
}

public class CreatePeriodDto
{
    [Range(1, byte.MaxValue)]
    public required byte PeriodNumber { get; set; }
    public required TimeOnly StartTime { get; set; }
    public required TimeOnly EndTime { get; set; }
}

public class UpdatePeriodDto
{
    [Range(1, byte.MaxValue)]
    public required byte PeriodNumber { get; set; }
    public required TimeOnly StartTime { get; set; }
    public required TimeOnly EndTime { get; set; }
}