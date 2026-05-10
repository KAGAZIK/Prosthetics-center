using System;
using System.Collections.Generic;

namespace WebApplication1;

public partial class УстановкаПротеза
{
    public int КодУстановки { get; set; }

    public int КодПациента { get; set; }

    public int КодПротеза { get; set; }

    public DateOnly? ДатаУстановки { get; set; }

    public string? ВрачОтветственный { get; set; }

    public string? Статус { get; set; }

    public virtual Пациент КодПациентаNavigation { get; set; } = null!;

    public virtual БионическийПротез? КодПротезаNavigation { get; set; }
    // Это мостик от записи об установке к характеристикам самого протеза
    
}
