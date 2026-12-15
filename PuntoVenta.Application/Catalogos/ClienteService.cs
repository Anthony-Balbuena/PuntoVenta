using PuntoVenta.Application.Abstractions;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;

namespace PuntoVenta.Application.Catalogos;

public sealed class ClienteService(
    IClienteRepository clienteRepository,
    IUnitOfWork unitOfWork) : IClienteService
{
    public async Task<IReadOnlyList<ClienteFormModel>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var clientes = await clienteRepository.GetAllAsync(cancellationToken);
        return clientes.Select(Map).ToArray();
    }

    public async Task<ClienteFormModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var cliente = await clienteRepository.GetByIdAsync(id, cancellationToken);
        return cliente is null ? null : Map(cliente);
    }

    public async Task<int> CreateAsync(
        ClienteFormModel model,
        CancellationToken cancellationToken = default)
    {
        var cliente = new Cliente
        {
            Nombre = model.Nombre,
            CedulaORnc = model.CedulaORnc,
            Telefono = model.Telefono,
            Correo = model.Correo
        };

        await clienteRepository.AddAsync(cliente, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return cliente.Id;
    }

    public async Task<bool> UpdateAsync(
        int id,
        ClienteFormModel model,
        CancellationToken cancellationToken = default)
    {
        var cliente = await clienteRepository.GetByIdAsync(id, cancellationToken);
        if (cliente is null)
        {
            return false;
        }

        cliente.Nombre = model.Nombre;
        cliente.CedulaORnc = model.CedulaORnc;
        cliente.Telefono = model.Telefono;
        cliente.Correo = model.Correo;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<ClienteDeleteResult> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var cliente = await clienteRepository.GetByIdAsync(id, cancellationToken);
        if (cliente is null)
        {
            return ClienteDeleteResult.NotFound;
        }

        if (await clienteRepository.HasSalesAsync(id, cancellationToken))
        {
            return ClienteDeleteResult.HasSales;
        }

        clienteRepository.Remove(cliente);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ClienteDeleteResult.Deleted;
    }

    private static ClienteFormModel Map(Cliente cliente) => new()
    {
        Id = cliente.Id,
        Nombre = cliente.Nombre,
        CedulaORnc = cliente.CedulaORnc,
        Telefono = cliente.Telefono,
        Correo = cliente.Correo
    };
}
