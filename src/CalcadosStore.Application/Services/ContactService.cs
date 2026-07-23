using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Entities;
using CalcadosStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CalcadosStore.Application.Services;

public class ContactService : IContactService
{
    private readonly IUnitOfWork _uow;
    public ContactService(IUnitOfWork uow) => _uow = uow;

    public async Task SubmitAsync(ContactMessage message)
    {
        await _uow.ContactMessages.AddAsync(message);
        await _uow.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ContactMessage>> GetAllAsync() =>
        await _uow.ContactMessages.Query().OrderByDescending(c => c.CreatedAt).ToListAsync();
}
