using System.Data;
using Microsoft.Data.SqlClient;

namespace Brimborium.Akloisbissle.SQLAlly;

public class AKBValueDefinitionTests {
    [Test]
    public async Task NullableDefinitionsPreserveTheirNonNullableCounterparts() {
        (AKBValueDefinition Required, AKBValueDefinition Nullable)[] pairs = [
            (new AKBValueBigInt("value", 3), new AKBValueBigIntQ("value", 3)),
            (new AKBValueBit("value", 3), new AKBValueBitQ("value", 3)),
            (new AKBValueChar("value", 3, 42), new AKBValueCharQ("value", 3, 42)),
            (new AKBValueDate("value", 3), new AKBValueDateQ("value", 3)),
            (new AKBValueDateTime("value", 3), new AKBValueDateTimeQ("value", 3)),
            (new AKBValueDateTime2("value", 3), new AKBValueDateTime2Q("value", 3)),
            (new AKBValueDateTimeOffset("value", 3), new AKBValueDateTimeOffsetQ("value", 3)),
            (new AKBValueDecimal("value", 3), new AKBValueDecimalQ("value", 3)),
            (new AKBValueFloat("value", 3), new AKBValueFloatQ("value", 3)),
            (new AKBValueImage("value", 3), new AKBValueImageQ("value", 3)),
            (new AKBValueInt("value", 3), new AKBValueIntQ("value", 3)),
            (new AKBValueJson("value", 3), new AKBValueJsonQ("value", 3)),
            (new AKBValueMoney("value", 3), new AKBValueMoneyQ("value", 3)),
            (new AKBValueNChar("value", 3, 42), new AKBValueNCharQ("value", 3, 42)),
            (new AKBValueNVarChar("value", 3, 42), new AKBValueNVarCharQ("value", 3, 42)),
            (new AKBValueReal("value", 3), new AKBValueRealQ("value", 3)),
            (new AKBValueSmallDateTime("value", 3), new AKBValueSmallDateTimeQ("value", 3)),
            (new AKBValueSmallInt("value", 3), new AKBValueSmallIntQ("value", 3)),
            (new AKBValueSmallMoney("value", 3), new AKBValueSmallMoneyQ("value", 3)),
            (new AKBValueStructured("value", 3, "dbo.Example"), new AKBValueStructuredQ("value", 3, "dbo.Example")),
            (new AKBValueTime("value", 3), new AKBValueTimeQ("value", 3)),
            (new AKBValueRowVersion("value", 3), new AKBValueRowVersionQ("value", 3)),
            (new AKBValueTinyInt("value", 3), new AKBValueTinyIntQ("value", 3)),
            (new AKBValueUniqueIdentifier("value", 3), new AKBValueUniqueIdentifierQ("value", 3)),
            (new AKBValueVarChar("value", 3, 42), new AKBValueVarCharQ("value", 3, 42)),
            (new AKBValueXml("value", 3), new AKBValueXmlQ("value", 3))
        ];

        foreach (var (required, nullable) in pairs) {
            await Assert.That(required.IsNullable).IsFalse();
            await Assert.That(nullable.IsNullable).IsTrue();
            await Assert.That(nullable.Name).IsEqualTo(required.Name);
            await Assert.That(nullable.Ordinal).IsEqualTo(required.Ordinal);
            await Assert.That(nullable.DbType).IsEqualTo(required.DbType);

            var requiredParameter = required.CreateParameter();
            var nullableParameter = nullable.CreateParameter();
            await Assert.That(nullableParameter.ParameterName).IsEqualTo(requiredParameter.ParameterName);
            await Assert.That(nullableParameter.SqlDbType).IsEqualTo(requiredParameter.SqlDbType);
            await Assert.That(nullableParameter.Size).IsEqualTo(requiredParameter.Size);

            var requiredRead = required.GetType().GetMethod("Read");
            var nullableRead = nullable.GetType().GetMethod("Read");
            if (requiredRead is null) {
                await Assert.That(nullableRead).IsNull();
            } else {
                await Assert.That(nullableRead?.ReturnType.Name).IsEqualTo(requiredRead.ReturnType.Name + "Q");
            }
        }

        var structured = new AKBValueStructuredQ("items", 0, "dbo.Example");
        await Assert.That(structured.TypeName).IsEqualTo("dbo.Example");
    }

    [Test]
    public async Task NullableParametersBindNullAndNonNullValues() {
        using SqlCommand command = new();
        var nullInteger = command.AddParameter(new AKBValueIntQ("nullInteger", 0), null);
        var integer = command.AddParameter(new AKBValueIntQ("integer", 1), 42);
        var nullString = command.AddParameter(new AKBValueNVarCharQ("nullString", 2, 20), null);
        var text = command.AddParameter(new AKBValueNVarCharQ("text", 3, 20), "hello");
        var required = command.AddParameter(new AKBValueInt("required", 4), 7);

        await Assert.That(nullInteger.Value).IsEqualTo(DBNull.Value);
        await Assert.That(integer.Value).IsEqualTo(42);
        await Assert.That(nullString.Value).IsEqualTo(DBNull.Value);
        await Assert.That(text.Value).IsEqualTo("hello");
        await Assert.That(text.Size).IsEqualTo(20);
        await Assert.That(text.SqlDbType).IsEqualTo(SqlDbType.NVarChar);
        await Assert.That(required.Value).IsEqualTo(7);
        await Assert.That(command.Parameters.Count).IsEqualTo(5);
    }

    [Test]
    public async Task NullableStringDefinitionsPreserveLengthBoundaries() {
        await Assert.That(new AKBValueCharQ("value", 0, -1).CreateParameter().Size).IsEqualTo(8000);
        await Assert.That(new AKBValueNCharQ("value", 0, 8000).CreateParameter().Size).IsEqualTo(8000);
        await Assert.That(new AKBValueVarCharQ("value", 0, -1).CreateParameter().Size).IsEqualTo(-1);
        await Assert.That(new AKBValueNVarCharQ("value", 0, 8000).CreateParameter().Size).IsEqualTo(-1);
    }

    [Test]
    public async Task NullableWrappersDistinguishNullFromDefaultValues() {
        var missingNumber = new ValueInt32Q(null);
        var zero = new ValueInt32Q(0);
        var missingString = new ValueStringQ(null);
        var emptyString = new ValueStringQ(string.Empty);
        var missingVersion = new ValueRowVersionQ(null);
        var zeroVersion = new ValueRowVersionQ(0);

        await Assert.That(missingNumber.IsNull).IsTrue();
        await Assert.That(missingNumber.Value).IsNull();
        await Assert.That(zero.IsNull).IsFalse();
        await Assert.That(zero.Value).IsEqualTo(0);
        await Assert.That(missingString.IsNull).IsTrue();
        await Assert.That(missingString.Value).IsNull();
        await Assert.That(emptyString.IsNull).IsFalse();
        await Assert.That(emptyString.Value).IsEqualTo(string.Empty);
        await Assert.That(missingVersion.IsNull).IsTrue();
        await Assert.That(zeroVersion.IsNull).IsFalse();
        await Assert.That(zeroVersion.Value.GetValueOrDefault(int.MinValue)).IsEqualTo(0L);
    }

    [Test]
    public async Task RequiredStringDoesNotExposeNull() {
        var value = new ValueString(string.Empty);
        await Assert.That(value.IsNull).IsFalse();
        await Assert.That(value.Value).IsEqualTo(string.Empty);

        var uninitialized = Assert.Throws(typeof(InvalidOperationException), () => { _ = default(ValueString).Value; });
        await Assert.That(uninitialized.Message).IsEqualTo("Value is not initialized");
        var nullArgument = Assert.Throws(typeof(ArgumentNullException), () => { _ = new ValueString(null!); });
        await Assert.That(nullArgument).IsNotNull();
    }
}
