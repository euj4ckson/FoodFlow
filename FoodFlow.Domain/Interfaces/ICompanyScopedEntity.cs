namespace FoodFlow.Domain.Interfaces;

public interface ICompanyScopedEntity
{
    Guid CompanyId { get; set; }
}
