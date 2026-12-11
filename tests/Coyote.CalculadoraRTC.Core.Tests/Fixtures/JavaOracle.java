// Development-only generator. Not required to build or run the .NET tests.
// Compile alongside the unmodified official ArredondamentoUtils.java.
import java.math.BigDecimal;
import java.math.BigInteger;
import java.util.Random;
import br.gov.serpro.rtc.shared.util.ArredondamentoUtils;

public class JavaOracle {
    private static void number(String operation, BigDecimal a, BigDecimal b, BigDecimal result) {
        System.out.println(operation + "\t" + a + "\t" + b + "\t" + result.toPlainString() + "\t" + result.scale());
    }
    private static void text(String operation, BigDecimal a, BigDecimal b, String result) {
        System.out.println(operation + "\t" + a + "\t" + b + "\t" + result + "\t-");
    }
    private static void emit(BigDecimal a, BigDecimal b) {
        number("multiply", a, b, ArredondamentoUtils.multiplicar(a, b));
        number("subtract", a, b, ArredondamentoUtils.subtrair(a, b));
        number("divide", a, b, ArredondamentoUtils.dividir(a, b));
        number("percent", a, b, ArredondamentoUtils.percentualParaFracao(a));
        number("fraction", a, b, ArredondamentoUtils.fracaoParaPercentual(a));
        number("fiscal", a, b, ArredondamentoUtils.arredondarValorFiscal(a));
        number("rate", a, b, ArredondamentoUtils.arredondarAliquotaPublicada(a));
        number("tens", a, b, ArredondamentoUtils.arredondarAliquota(a, -1));
        text("currencyText", a, b, ArredondamentoUtils.formatarMoeda(a));
        text("rateText", a, b, ArredondamentoUtils.formatarAliquota(a));
        text("quantityText", a, b, ArredondamentoUtils.formatarQuantidade(a));
    }
    public static void main(String[] args) {
        String[][] edges = {
            {"1", "3"}, {"0.0001", "3"}, {"1.00", "2"}, {"1", "2.00"},
            {"0E+3", "2.0"}, {"1E+3", "2E+2"}, {"-1", "3"}, {"1", "-3"},
            {"12345678901234567890123456789012345", "10"},
            {"12345678901234567890123456789012355", "10"},
            {"99999999999999999999999999999999995", "10"},
            {"2.00500000000000000000000000000000001", "1"},
            {"2.00499999999999999999999999999999999", "1"}
        };
        for (String[] edge : edges) emit(new BigDecimal(edge[0]), new BigDecimal(edge[1]));
        Random random = new Random(20261117L);
        for (int i = 0; i < 100; i++) {
            BigInteger numerator = new BigInteger(180, random);
            BigInteger denominator = new BigInteger(130, random).add(BigInteger.ONE);
            if (random.nextBoolean()) numerator = numerator.negate();
            if (random.nextBoolean()) denominator = denominator.negate();
            emit(new BigDecimal(numerator, random.nextInt(88) - 12),
                 new BigDecimal(denominator, random.nextInt(70) - 10));
        }
    }
}
