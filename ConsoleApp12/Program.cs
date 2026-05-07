using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12 //課題【No.32-21】インターフェースと抽象クラス
{
    public interface IBillable //インターフェイス IBillableを作成
    {
        int CostForDay(int hoursWorked); //メソッド
    }
    public abstract class Employee : IBillable //抽象クラスEmployee
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Employee(string id, string name)
        {
            this.Id = id;
            this.Name = name;
        }
        public abstract int CostForDay(int hoursWorked);
    }
    public class FullTimeEmployee : Employee
    {
        public FullTimeEmployee(string id, string name)
            : base(id, name) { }
        public override int CostForDay(int hoursWorked)
        {
            if (hoursWorked > 8)
            {
                return (1250 * 8) + ((hoursWorked - 8) * 1250 * 5 / 4);
            }
            else
            {
                return 1250 * hoursWorked;
            }
        } //FullTimeEmployee-1時間1250円、8時間超過は1.25倍
    }
    public class ContractEmployee : Employee
    {
        public ContractEmployee(string id, string name)
            : base(id, name) { }
        public override int CostForDay(int hoursWorked)
        {
            return 1000 * hoursWorked; //ContractEmployee-1時間1000円
        }
    }

    internal class Program
        {
            static void Main(string[] args)

            {
                List<IBillable> employees = new List<IBillable>();
                employees.Add(new ContractEmployee("E001", "山田太郎"));
                employees.Add(new FullTimeEmployee("C001", "佐藤花子"));
                foreach (IBillable emp in employees)
                {
                    int costForDay = emp.CostForDay(9);
                    Console.WriteLine($"日給:{costForDay}円");
                }
                //日給: 11562円
                //日給: 9000円
            }
        }

    }
