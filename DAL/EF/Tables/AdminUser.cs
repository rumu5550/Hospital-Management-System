using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class AdminUser
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;
}
