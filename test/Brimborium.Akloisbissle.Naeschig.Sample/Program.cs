using Microsoft.Extensions.DependencyInjection;

namespace Brimborium.Akloisbissle.Naeschig.Sample;

public class Program {
    public static void Main(string[] args) {
        Microsoft.Extensions.DependencyInjection.ServiceCollection serviceBuilder = new();
        serviceBuilder.AddBrimboriumAkloisbissleNaeschig();
        serviceBuilder.AddBrimboriumAkloisbissleNaeschigSample();
        var globalServiceProvider = serviceBuilder.BuildServiceProvider();
        var resolver = globalServiceProvider.GetRequiredService<AKBNResolver>();
        // resolver
        globalServiceProvider.Dispose();
    }
}

public class Sample1 : AKBNInstance {
    public AKBNParameter<string> Parameter1 { get; } = new AKBNParameter<string>(nameof(Parameter1));
    public AKBNParameter<string> Parameter2 { get; } = new AKBNParameter<string>(nameof(Parameter2));
    public AKBNParameter<string> Parameter3 { get; } = new AKBNParameter<string>(nameof(Parameter3));
}
[Injectio.Attributes.RegisterSingleton<AKBNInstanceAccessor<Sample1>>()]
public class Sample1Accessor : AKBNInstanceAccessor<Sample1> { }

public class Sample2 : AKBNInstance {
    public readonly AKBNParameter<string> Parameter1 = new AKBNParameter<string>(nameof(Parameter1));
    public readonly AKBNParameter<string> Parameter2 = new AKBNParameter<string>(nameof(Parameter2));
    public readonly AKBNParameter<string> Parameter3 = new AKBNParameter<string>(nameof(Parameter3));
}

[Injectio.Attributes.RegisterSingleton<AKBNInstanceAccessor<Sample2>>()]
public class Sample2Accessor : AKBNInstanceAccessor<Sample2> {

    public override List<AKBNParameter> GetParameters(Sample2 instance, List<AKBNParameter> listParameter) {
        listParameter.Add(instance.Parameter1);
        listParameter.Add(instance.Parameter2);
        listParameter.Add(instance.Parameter3);
        return listParameter;
    }
}