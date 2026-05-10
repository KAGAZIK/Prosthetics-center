using System;
using System.Collections.Generic;

namespace WebApplication1;

public partial class БионическийПротез
{
    public int КодПротеза { get; set; }

    public string? ТипКонечности { get; set; }

    public string? Модель { get; set; }

    public string? Производитель { get; set; }

    public string? НаличиеМиоДатчиков { get; set; }

    public string? СрокСлужбы { get; set; }

    public decimal? Стоимость { get; set; }

    public virtual ICollection<ГарантийныйТалон> ГарантийныйТалонs { get; set; } = new List<ГарантийныйТалон>();

    public virtual ICollection<СервисноеОбслуживание> СервисноеОбслуживаниеs { get; set; } = new List<СервисноеОбслуживание>();

    public virtual ICollection<УстановкаПротеза> УстановкаПротезаs { get; set; } = new List<УстановкаПротеза>();
}
