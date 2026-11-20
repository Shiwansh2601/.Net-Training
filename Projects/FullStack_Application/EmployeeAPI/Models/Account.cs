using System;
using System.Collections.Generic;

namespace EmployeeAPI.Models;

public partial class Account
{
    public int AccountId { get; set; }

    public string? UserName { get; set; }

    public string? AccountPassword { get; set; }

    public string? Email { get; set; }
}
