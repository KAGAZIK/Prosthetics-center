using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1;

public partial class ГарантийныйТалон
{
    public int НомерТалона { get; set; }

    public int КодПротеза { get; set; }

    public int КодПациента { get; set; }

    public string? СрокГарантии { get; set; }

    public string? УсловияГарантии { get; set; }

    public virtual Пациент КодПациентаNavigation { get; set; } = null!;
    public DateOnly? ДатаОкончанияГарантии { get; set; }

    public int КодУстановки { get; set; } // Внешний ключ

    [ForeignKey("КодУстановки")] // Добавь этот атрибут (нужен using System.ComponentModel.DataAnnotations.Schema;)
    public virtual УстановкаПротеза КодУстановкиNavigation { get; set; } = null!;
    public virtual БионическийПротез КодПротезаNavigation { get; set; } = null!;
}
