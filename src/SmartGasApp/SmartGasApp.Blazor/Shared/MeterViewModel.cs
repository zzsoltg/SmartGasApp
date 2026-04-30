using Microsoft.AspNetCore.Components;

using SmartGasApp.Blazor.Data;
using SmartGasApp.Blazor.Repository.Interface;

using System;

namespace SmartGasApp.Blazor.Shared;

public class MeterViewModel
{
    [Inject]
    public IAddressRepository AddressRepository { get; set; } = default!;

    public Guid Id { get; set; }
    public string Location { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public decimal CurrentRead { get; set; }
    public Guid AddressId { get; set; } = new();

    public Address Address { get; set; } = new();

}
