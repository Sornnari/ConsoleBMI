namespace ConsoleBMI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ส่วนหัวโปรแกรม
            Console.WriteLine("----------------------------------");
            Console.WriteLine("    โปรแกรมคำนวณค่าดัชนีมวลกาย (BMI)");
            Console.WriteLine("----------------------------------");

            // รับค่าจากผู้ใช้งาน 
            // รับน้ำหนัก
            Console.Write("กรุณาระบุน้ำหนัก (kg): ");
            double weight;
            while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
            {
                Console.Write("ค่าไม่ถูกต้อง กรุณาระบุน้ำหนักใหม่ (kg): ");
            }

            // รับส่วนสูง 
            Console.Write("กรุณาระบุส่วนสูง (cm): ");
            double heightCm;
            while (!double.TryParse(Console.ReadLine(), out heightCm) || heightCm <= 0)
            {
                Console.Write("ค่าไม่ถูกต้อง กรุณาระบุส่วนสูงใหม่ (cm): ");
            }

            // การคำนวณ 
            // แปลงส่วนสูงจาก cm เป็น m
            double heightM = heightCm / 100;

            // สูตร BMI = น้ำหนัก / (ส่วนสูงเมตร ^ 2)
            double bmi = weight / (heightM * heightM);

            // 4. การแปลผล (Interpretation) - ใช้เกณฑ์เอเชีย/ไทย
            string result = "";
            if (bmi < 18.5)
            {
                result = "น้ำหนักน้อย / ผอม";
            }
            else if (bmi >= 18.5 && bmi <= 22.9)
            {
                result = "ปกติ (สมส่วน)";
            }
            else if (bmi >= 23.0 && bmi <= 24.9)
            {
                result = "น้ำหนักเกิน (ท้วม)";
            }
            else if (bmi >= 25.0 && bmi <= 29.9)
            {
                result = "อ้วนระดับ 1";
            }
            else // bmi >= 30
            {
                result = "อ้วนระดับ 2 (อ้วนมาก)";
            }

            // 5. แสดงผลลัพธ์ (Output)
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"ค่า BMI ของคุณคือ: {bmi:F2}"); // F2 คือทศนิยม 2 ตำแหน่ง
            Console.WriteLine($"ผลการประเมิน: {result}");
            Console.WriteLine("----------------------------------");

            // รอรับค่าเพื่อไม่ให้หน้าจอปิดทันที
            Console.WriteLine("กด Enter เพื่อจบการทำงาน...");
            Console.ReadLine();
        }
    }
}
