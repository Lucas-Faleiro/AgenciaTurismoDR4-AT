namespace AgenciaDeTurismo.Services
{
    public delegate decimal CalculateDelegate(decimal preco);


    public class PacoteTuristicoService
    {
        public static decimal TenPercentDiscount(decimal preco) => preco * 0.9m;
        //Professor, o enunciado pedia <int, int, decimal> porém mudei para <int, decimal, decimal> pois no enunciado pede o preço da diaria e se eu colocasse int ficaria sem os centavos, caso houvesse.
        public static readonly Func<int, decimal, decimal> CalculateTotal = (qtdDias, valorDiaria) => qtdDias * valorDiaria;
    }

}
