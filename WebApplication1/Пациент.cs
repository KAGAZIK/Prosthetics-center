using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Добавь это
using System.ComponentModel.DataAnnotations.Schema; // Добавь это

namespace WebApplication1;

public partial class Пациент
{
    [Key] // Указывает, что это первичный ключ
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Указывает, что это IDENTITY (автоинкремент)
    public int КодПациента { get; set; }

    public string? Фио { get; set; }

    public DateOnly? ДатаРождения { get; set; }

    public string? КонтактныеДанные { get; set; }

    public string? Статус { get; set; }

    public string? Адрес { get; set; }

    public string? МедицинскийДиагноз { get; set; }

    public virtual ICollection<УстановкаПротеза> УстановкаПротезаs { get; set; } = new List<УстановкаПротеза>();
    public virtual ICollection<ГарантийныйТалон> ГарантийныйТалонs { get; set; } = new List<ГарантийныйТалон>();
}