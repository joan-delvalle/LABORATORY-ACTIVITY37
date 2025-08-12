using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY37
{
    internal class Program
    {

        class Applicant
        {
            public string Name { get; set; }
            public double GPA { get; set; }
            public double Income { get; set; }
            public List<string> Extracurriculars { get; set; }
            public int Awards { get; set; }

            public Applicant(string name, double gpa, double income, List<string> extracurriculars, int awards)
            {
                Name = name;
                GPA = gpa;
                Income = income;
                Extracurriculars = extracurriculars.Select(e => e.ToLower()).ToList();
                Awards = awards;
            }
        }

        class Scholarship
        {
            public string Name { get; set; }
            public Func<Applicant, (bool, string)> Evaluate { get; set; }

            public Scholarship(string name, Func<Applicant, (bool, string)> eval)
            {
                Name = name;
                Evaluate = eval;
            }
        }

        static void Main()
        {
            List<Scholarship> scholarships = new List<Scholarship>
            {
                new Scholarship("Academic Excellence", a =>
                {
                    if (a.GPA >= 3.8)
                        return (true, "GPA meets requirement (>= 3.8)");
                    return (false, "GPA below 3.8");
                }),

                new Scholarship("Need-Based", a =>
                {
                    if (a.Income <= 20000)
                        return (true, "Income within limit (<= 20,000)");
                    return (false, "Income exceeds limit");
                }),

                new Scholarship("Leadership Award", a =>
                {
                    if (a.Extracurriculars.Contains("student council") || a.Extracurriculars.Contains("club president"))
                        return (true, "Has leadership role in extracurriculars");
                    return (false, "No leadership extracurriculars found");
                }),

                new Scholarship("Athletic Scholarship", a =>
                {
                    if (a.Extracurriculars.Contains("sports") && a.GPA >= 2.5)
                        return (true, "Active in sports and GPA >= 2.5");
                    return (false, "Does not meet sports + GPA requirements");
                }),

                new Scholarship("Achievement Award", a =>
                {
                    if (a.Awards >= 3)
                        return (true, "Has 3 or more awards");
                    return (false, "Fewer than 3 awards");
                })
            };

            Console.Write("Enter number of applicants: ");
            int count = int.Parse(Console.ReadLine());
            List<Applicant> applicants = new List<Applicant>();

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nApplicant {i + 1}:");

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("GPA: ");
                double gpa = double.Parse(Console.ReadLine());

                Console.Write("Annual Income: ");
                double income = double.Parse(Console.ReadLine());

                Console.Write("Extracurriculars (comma separated): ");
                List<string> extras = Console.ReadLine()
                    .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(e => e.Trim())
                    .ToList();

                Console.Write("Number of Awards: ");
                int awards = int.Parse(Console.ReadLine());

                applicants.Add(new Applicant(name, gpa, income, extras, awards));
            }

            Console.WriteLine("\nScholarship Eligibility Results:");
            foreach (var applicant in applicants)
            {
                Console.WriteLine($"\nApplicant: {applicant.Name}");
                bool anyEligible = false;

                foreach (var scholarship in scholarships)
                {
                    var (eligible, reason) = scholarship.Evaluate(applicant);
                    Console.WriteLine($" - {scholarship.Name}: {(eligible ? "Eligible" : "Not Eligible")} ({reason})");
                    if (eligible) anyEligible = true;
                }

                if (!anyEligible)
                    Console.WriteLine("   No scholarships eligible for this applicant.");
            }
        }

    }
}
    
