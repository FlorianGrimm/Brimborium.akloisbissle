
namespace Brimborium.Akloisbissle.SQLGeneration;

public interface IAKBRenderable {
    void Render(AKBRenderWriter code);
}

public sealed class AKBRenderWriter {
    public readonly StringBuilder Code;
    public readonly string Indentation;
    public AKBRenderWriter(string Indentation, StringBuilder code) {
        this.Indentation = Indentation;
        this.Code = code;
    }
    public AKBRenderWriter IncrementIndentation() {
        return new(this.Indentation + "    ", this.Code);
    }
    public AKBRenderWriter AppendIndentation() {
        this.Code.Append(this.Indentation);
        return this;
    }

    public AKBRenderWriter Append(string value) {
        this.Code.Append(value);
        return this;
    }
    public AKBRenderWriter AppendLine() {
        this.Code.AppendLine();
        return this;
    }

    public AKBRenderWriter AppendList(
        IEnumerable<string?> listLines,
        bool indentation = false,
        string prefix = "",
        string prefixFirst = "",
        string prefixMiddle = "",
        string prefixLast = "",
        string suffixFirst = "",
        string suffixMiddle = "",
        string suffixLast = "",
        string suffix = "",
        string ifEmpty = "",
        bool noNewLineOnLast = false
        ) {
        var listLinesNotEmpty = listLines.Where(line => line is { Length: > 0 }).ToList();
        var count = listLinesNotEmpty.Count;
        if (0 == count) {
            if (ifEmpty is { Length: > 0 }) {
                if (indentation) {
                    this.Code.Append(this.Indentation);
                }
                this.Code.Append(ifEmpty).AppendLine();
            }
        } else {
            int lastIndex = count - 1;
            for (int i = 0; i < listLinesNotEmpty.Count; i++) {
                var item = listLinesNotEmpty[i];
                if (indentation) {
                    this.Code.Append(this.Indentation);
                }
                if (i == 0) {
                    this.Code.Append(prefix).Append(prefixFirst);
                } else if (i == lastIndex) {
                    this.Code.Append(prefix).Append(prefixLast);
                } else {
                    this.Code.Append(prefix).Append(prefixMiddle);
                }
                this.Code.Append(item);
                if (i == lastIndex) {
                    this.Code.Append(suffixLast).Append(suffix);
                } else if (i == 0) {
                    this.Code.Append(suffixFirst).Append(suffix);
                } else {
                    this.Code.Append(suffixMiddle).Append(suffix);
                }
                if (noNewLineOnLast && i == lastIndex) {
                    // do nothing
                } else {
                    this.Code.AppendLine();
                }
            }
        }
        return this;
    }
    public AKBRenderWriter AppendList(
        IEnumerable<IAKBRenderable?> listLines,
        bool indentation = false,
        string prefix = "",
        string prefixFirst = "",
        string prefixMiddle = "",
        string prefixLast = "",
        string suffixFirst = "",
        string suffixMiddle = "",
        string suffixLast = "",
        string suffix = "",
        string ifEmpty = "",
        bool newLineOnFirst = true,
        bool newLineOnMiddle = true,
        bool newLineOnLast = true
        ) {
        var listLinesNotEmpty = listLines.Where(
            line => line is AKBConstRenderable constRenderable 
                ? !constRenderable.IsEmpty
                : true)
            .ToList();
        var count = listLinesNotEmpty.Count;
        if (0 == count) {
            if (ifEmpty is { Length: > 0 }) {
                if (indentation) {
                    this.Code.Append(this.Indentation);
                }
                this.Code.Append(ifEmpty).AppendLine();
            }
        } else {
            int lastIndex = count - 1;
            for (int i = 0; i < listLinesNotEmpty.Count; i++) {
                if (listLinesNotEmpty[i] is not { } item) {
                    continue;
                }

                if (indentation) {
                    this.Code.Append(this.Indentation);
                }
                if (i == 0) {
                    this.Code.Append(prefix).Append(prefixFirst);
                } else if (i == lastIndex) {
                    this.Code.Append(prefix).Append(prefixLast);
                } else {
                    this.Code.Append(prefix).Append(prefixMiddle);
                }
                item.Render(this);
                if (i == lastIndex) {
                    this.Code.Append(suffixLast).Append(suffix);
                } else if (i == 0) {
                    this.Code.Append(suffixFirst).Append(suffix);
                } else {
                    this.Code.Append(suffixMiddle).Append(suffix);
                }

                if (i == 0) {
                    if (newLineOnFirst) {
                        this.Code.AppendLine();
                    }
                } else if (i == lastIndex) {
                    if (newLineOnLast) {
                        this.Code.AppendLine();
                    }
                } else {
                    if (newLineOnMiddle) {
                        this.Code.AppendLine();
                    }
                }
            }
        }
        return this;
    }
}
public sealed class AKBFuncRenderable(
    Action<AKBRenderWriter> fnRender
    ) : IAKBRenderable {
    public readonly Action<AKBRenderWriter> FnRender = fnRender;

    public void Render(AKBRenderWriter code) {
        this.FnRender(code);
    }
    public static explicit operator AKBFuncRenderable(Action<AKBRenderWriter> fnRender) => new(fnRender);
}

public sealed class AKBConstRenderable(string? content) : IAKBRenderable {
    public readonly string Content = content ?? string.Empty;

    public void Render(AKBRenderWriter code) {
        code.Append(this.Content);
    }

    public bool IsEmpty => this.Content.Length == 0;
    public static explicit operator AKBConstRenderable(string? content) => new(content);
}

public sealed partial class AKBCSharpFile : IAKBRenderable {
    public string FileName { get; set; } = "";

    public required string NamespaceName { get; init; }

    public List<IAKBRenderable> ListContent { get; } = [];

    public void Render(AKBRenderWriter code) {
        code.Append("namespace ").Append(this.NamespaceName).Append(";").AppendLine()
            .AppendLine();
        foreach (var content in this.ListContent) {
            content.Render(code);
        }
    }
}

public partial class AKBCSharpNamespaceContent : IAKBRenderable {
    public required string NamespaceName { get; init; }

    public List<IAKBRenderable> ListContent { get; } = [];

    public virtual void Render(AKBRenderWriter code) {
        foreach (var content in this.ListContent) {
            content.Render(code);
        }
    }
}
public partial class AKBCSharpTypeContent : IAKBRenderable {
    public required AKBCSharpName TypeName { get; init; }
    
    public List<IAKBRenderable> ListContent { get; } = [];
    
    public AKBCSharpTypeContent Add(IAKBRenderable content) {
        this.ListContent.Add(content);
        return this;
    }

    public virtual void Render(AKBRenderWriter code) {
        foreach (var content in this.ListContent) {
            content.Render(code);
        }
    }
}
public partial class AKBCSharpTypeMemberContent : IAKBRenderable {
    public required AKBCSharpName TypeName { get; init; }
    public required AKBCSharpName MemberName { get; init; }
    public List<IAKBRenderable> ListContent { get; } = [];
    public virtual void Render(AKBRenderWriter code) {
        foreach (var content in this.ListContent) {
            content.Render(code);
        }
    }
}

public partial class AKBCSharpClass : AKBCSharpTypeContent {
    public string Visibility { get; set; } = "public";
    public bool IsSealed { get; set; } = false;
    public bool IsPartial { get; set; } = false;
    public bool IsStatic { get; set; } = false;
    public bool IsAbstract { get; set; } = false;
    public string? BaseClass { get; set; } = null;
    public List<string> ListInterfaces { get; set; } = [];
    public override void Render(AKBRenderWriter code) {
        if (this.Visibility is { Length: > 0 } visibility) {
            code.Append(visibility).Append(" ");
        }
        if (this.IsStatic) {
            code.Append("static ");
        } else if (this.IsAbstract) {
            code.Append("abstract ");
        } else if (this.IsSealed) {
            code.Append("sealed ");
        }
        if (this.IsPartial) {
            code.Append("partial ");
        }
        code.Append("class ").Append(this.TypeName.Name);
        var code1 = code
            .IncrementIndentation()
            .AppendList(
                ((this.BaseClass is { Length: > 0 } baseClass) ? new string[] { baseClass } : [])
                    .Concat(this.ListInterfaces),
                indentation: true,
                prefix: "",
                prefixFirst: ": ",
                prefixMiddle: ", ",
                prefixLast: ", ",
                suffixFirst: "",
                suffixMiddle: "",
                suffixLast: "{",
                suffix: "",
                ifEmpty: "{"
            )
            .Append(" {").AppendLine();
        foreach (var content in this.ListContent) {
            content.Render(code1);
        }
        code.Append("}");
    }
}

public partial class AKBCSharpMemberVariable : AKBCSharpTypeMemberContent {
    public string Visibility { get; set; } = "public";
    public bool IsStatic { get; set; } = false;
    public bool IsReadOnly { get; set; } = false;
    public string MemberType { get; set; } = "";
    public string? InitialValue { get; set; } = null;
    public override void Render(AKBRenderWriter code) {
        if (this.Visibility is { Length: > 0 } visibility) {
            code.Append(visibility).Append(" ");
        }
        if (this.IsStatic) {
            code.Append("static ");
        }
        if (this.IsReadOnly) {
            code.Append("readonly ");
        }
        code.Append(MemberType).Append(" ").Append(this.MemberName.Name);
        if (this.InitialValue is { Length: > 0 } initialValue) {
            code.Append(" = ").Append(initialValue);
        }
        code.Append(";").AppendLine();
        base.Render(code);
    }
}

public partial class AKBCSharpProperty : AKBCSharpTypeMemberContent {
    public string Visibility { get; set; } = "public";
    public bool IsStatic { get; set; } = false;
    public bool IsRequired { get; set; } = false;
    public bool HasGetter { get; set; } = true;
    public bool HasSetter { get; set; } = true;
    public bool HasInit { get; set; } = true;
    public string? Initializer { get; set; } = null;

    public override void Render(AKBRenderWriter code) {
        if (this.Visibility is { Length: > 0 } visibility) {
            code.Append(visibility).Append(" ");
        }
        if (this.IsStatic) {
            code.Append("static ");
        }
        if (this.IsRequired) {
            code.Append("required ");
        }
        code.Append(this.TypeName.FullName).Append(" ").Append(this.MemberName.Name).Append(" { ");
        if (this.HasGetter) {
            code.Append("get; ");
        }
        if (this.HasSetter) {
            code.Append("set; ");
        }
        if (this.HasInit) {
            code.Append("set; ");
        }
        code.Append("}");
        if (this.Initializer is { Length: > 0 } initialValue) {
            code.Append(" = ").Append(initialValue);
        }
        code.AppendLine();
        base.Render(code);
    }
}
public partial class AKBCSharpMethod : AKBCSharpTypeMemberContent {
    public string Visibility { get; set; } = "public";
    public bool IsStatic { get; set; } = false;
    public bool IsAsync { get; set; } = false;
    public List<string> ListParameter { get; } = [];

    public override void Render(AKBRenderWriter code) {
        code.AppendIndentation();
        if (this.Visibility is { Length: > 0 } visibility) {
            code.Append(visibility).Append(" ");
        }
        if (this.IsStatic) {
            code.Append("static ");
        }
        if (this.IsAsync) {
            code.Append("async ");
        }
        code.Append(this.TypeName.FullName)
            .Append(" ")
            .Append(this.MemberName.Name)
            .Append("(")
            .Append(string.Join(", ", this.ListParameter))
            .Append(") {")
            .AppendLine();

        var bodyCode = code.IncrementIndentation();
        base.Render(bodyCode);

        code.AppendIndentation().Append("}").AppendLine();
    }
}
