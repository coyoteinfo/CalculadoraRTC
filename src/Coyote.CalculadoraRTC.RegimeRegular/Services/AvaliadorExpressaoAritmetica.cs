using System;
using System.Collections.Generic;
using Coyote.CalculadoraRTC.Core.Numerics;

namespace Coyote.CalculadoraRTC.RegimeRegular.Services
{
    internal sealed class AvaliadorExpressaoAritmetica
    {
        internal const int TamanhoMaximo = 4096;
        internal const int ProfundidadeMaxima = 64;

        internal ExactDecimal Avaliar(string expressao, IDictionary<string, ExactDecimal> variaveis)
        {
            if (expressao == null)
            {
                throw new ArgumentNullException("expressao");
            }

            if (variaveis == null)
            {
                throw new ArgumentNullException("variaveis");
            }

            if (expressao.Length > TamanhoMaximo)
            {
                throw new FormatException("A expressao excede o tamanho permitido.");
            }

            var leitura = new Leitura(expressao, variaveis);
            return leitura.Avaliar();
        }

        private sealed class Leitura
        {
            private readonly string expressao;
            private readonly IDictionary<string, ExactDecimal> variaveis;
            private int posicao;
            private int profundidade;

            internal Leitura(string expressao, IDictionary<string, ExactDecimal> variaveis)
            {
                this.expressao = expressao;
                this.variaveis = variaveis;
            }

            internal ExactDecimal Avaliar()
            {
                ExactDecimal resultado = Somar();
                IgnorarEspacos();

                if (posicao != expressao.Length)
                {
                    throw new FormatException("Caractere inesperado na expressao.");
                }

                return resultado;
            }

            private ExactDecimal Somar()
            {
                ExactDecimal resultado = Multiplicar();

                while (true)
                {
                    if (Consumir('+'))
                    {
                        resultado = resultado.Add(Multiplicar());
                    }
                    else if (Consumir('-'))
                    {
                        resultado = resultado.Subtract(Multiplicar());
                    }
                    else
                    {
                        return resultado;
                    }
                }
            }

            private ExactDecimal Multiplicar()
            {
                ExactDecimal resultado = LerOperando();

                while (true)
                {
                    if (Consumir('*'))
                    {
                        resultado = TaxMath.Multiply(resultado, LerOperando());
                    }
                    else if (Consumir('/'))
                    {
                        resultado = TaxMath.Divide(resultado, LerOperando());
                    }
                    else
                    {
                        return resultado;
                    }
                }
            }

            private ExactDecimal LerOperando()
            {
                bool negativo = false;

                while (true)
                {
                    if (Consumir('+'))
                    {
                        continue;
                    }

                    if (Consumir('-'))
                    {
                        negativo = !negativo;
                        continue;
                    }

                    break;
                }

                ExactDecimal valor = LerPrimario();

                if (negativo)
                {
                    return ExactDecimal.Zero.Subtract(valor);
                }

                return valor;
            }

            private ExactDecimal LerPrimario()
            {
                IgnorarEspacos();

                if (Consumir('('))
                {
                    profundidade++;

                    if (profundidade > ProfundidadeMaxima)
                    {
                        throw new FormatException("A expressao excede a profundidade permitida.");
                    }

                    ExactDecimal valor = Somar();

                    if (!Consumir(')'))
                    {
                        throw new FormatException("Parenteses nao fechado.");
                    }

                    profundidade--;
                    return valor;
                }

                if (posicao >= expressao.Length)
                {
                    throw new FormatException("Operando ausente.");
                }

                char caractere = expressao[posicao];

                if (EhDigito(caractere) || caractere == '.')
                {
                    return LerNumero();
                }

                if (EhInicioVariavel(caractere))
                {
                    return LerVariavel();
                }

                throw new FormatException("Operando invalido.");
            }

            private ExactDecimal LerNumero()
            {
                int inicio = posicao;
                bool encontrouDigito = false;

                while (posicao < expressao.Length && EhDigito(expressao[posicao]))
                {
                    encontrouDigito = true;
                    posicao++;
                }

                if (posicao < expressao.Length && expressao[posicao] == '.')
                {
                    posicao++;

                    while (posicao < expressao.Length && EhDigito(expressao[posicao]))
                    {
                        encontrouDigito = true;
                        posicao++;
                    }
                }

                if (!encontrouDigito)
                {
                    throw new FormatException("Constante numerica invalida.");
                }

                return ExactDecimal.Parse(expressao.Substring(inicio, posicao - inicio));
            }

            private ExactDecimal LerVariavel()
            {
                int inicio = posicao;
                posicao++;

                while (posicao < expressao.Length && EhParteVariavel(expressao[posicao]))
                {
                    posicao++;
                }

                string nome = expressao.Substring(inicio, posicao - inicio);

                foreach (KeyValuePair<string, ExactDecimal> variavel in variaveis)
                {
                    if (string.Equals(variavel.Key, nome, StringComparison.Ordinal))
                    {
                        if (variavel.Value == null)
                        {
                            throw new ArgumentException("A variavel possui valor nulo: " + nome, "variaveis");
                        }

                        return variavel.Value;
                    }
                }

                throw new ArgumentException("Variavel desconhecida: " + nome, "variaveis");
            }

            private bool Consumir(char esperado)
            {
                IgnorarEspacos();

                if (posicao < expressao.Length && expressao[posicao] == esperado)
                {
                    posicao++;
                    return true;
                }

                return false;
            }

            private void IgnorarEspacos()
            {
                while (posicao < expressao.Length && char.IsWhiteSpace(expressao[posicao]))
                {
                    posicao++;
                }
            }

            private static bool EhDigito(char caractere)
            {
                return caractere >= '0' && caractere <= '9';
            }

            private static bool EhInicioVariavel(char caractere)
            {
                return (caractere >= 'a' && caractere <= 'z')
                    || (caractere >= 'A' && caractere <= 'Z')
                    || caractere == '_';
            }

            private static bool EhParteVariavel(char caractere)
            {
                return EhInicioVariavel(caractere) || EhDigito(caractere);
            }
        }
    }
}
