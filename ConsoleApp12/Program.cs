using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    interface IBillable //インターフェイス IBillableを作成
    {
        int CostForDay(int hoursWorked); //メソッド
    }
    abstract class Employee :IBillable //抽象クラスEmployee
    {
        abstract int CostForDay(int hoursWorked); 
    }

    internal class Program //ここでreturn使用？
    {
        //FullTimeEmployee-1時間1250円、8時間超過は1.25倍
        //ContractEmployee-1時間1000円

        static void Main(string[] args)
        
        {
        //日給: 11562円
        //日給: 9000円
        }
    }
}
