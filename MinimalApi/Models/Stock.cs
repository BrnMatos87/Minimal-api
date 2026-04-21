    namespace MinimalApi.Models
    {
        /// <summary>
        /// Representa uma operação ou posição de um ativo financeiro.
        /// </summary>
        public class Stock
        {
            /// <summary>
            /// Identificador único do registro.
            /// </summary>
            /// <example>1</example>
            public int Id { get; set; }

            /// <summary>
            /// Código do ativo na bolsa.
            /// </summary>
            /// <example>PETR4</example>
            public string Symbol { get; set; }

            /// <summary>
            /// Tipo da operação realizada.
            /// </summary>
            /// <example>BUY</example>
            public string Action { get; set; }

            /// <summary>
            /// Quantidade de ativos na operação.
            /// </summary>
            /// <example>100</example>
            public int Quantity { get; set; }
        }
    }

