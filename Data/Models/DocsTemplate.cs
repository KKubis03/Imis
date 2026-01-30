using System;
using System.Collections.Generic;

namespace Imis.Data.Models;

public partial class DocsTemplate
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string TemplateType { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public DateTime CreationDateTime { get; set; }

    public DateTime? EditDateTime { get; set; }

    public DateTime? DeleteDateTime { get; set; }

    public bool IsActive { get; set; }
}
