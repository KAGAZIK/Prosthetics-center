using System;
using System.Collections.Generic;

namespace WebApplication1;

public partial class СервисноеОбслуживание
{
    public int КодОбслуживания { get; set; }

    public int КодПротеза { get; set; }

    public DateOnly? ДатаОбращения { get; set; }

    public string? ВидРабот { get; set; }

    public string? Результат { get; set; }

    public decimal? СтоимостьРабот { get; set; }

    public virtual БионическийПротез КодПротезаNavigation { get; set; } = null!;
}
