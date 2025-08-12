using InfoMate.Backend.Models;

namespace InfoMate.Backend.Data
{
    public static class SeedData
    {
        public static void Initialize(InfoMateDbContext context)
        {
            if (context.FAQs.Any())
            {
                return;   // DB has been seeded
            }

            var faqs = new List<FAQ>
            {
                // Company Overview & Culture
                new FAQ
                {
                    Question = "What is Cognizant and what does it do?",
                    Answer = "Cognizant is a leading professional services company, transforming clients' business, operating and technology models for the digital era. The company's industry-based consultative approach helps clients envision, build, and run more innovative and efficient businesses. Headquartered in Teaneck, New Jersey (U.S.), Cognizant is ranked among the world's leading professional services companies.",
                    Category = "Company Overview",
                    Keywords = new List<string> { "company", "overview", "about", "services", "business" }
                },
                new FAQ
                {
                    Question = "What is Cognizant's work culture like?",
                    Answer = "Cognizant has a collaborative and innovative work culture that emphasizes continuous learning, diversity, and work-life balance. The company promotes an inclusive environment where employees are encouraged to share ideas and contribute to solutions. The culture is characterized by its focus on innovation, client-centricity, and professional growth. Teams work in an agile environment with modern tools and methodologies.",
                    Category = "Culture",
                    Keywords = new List<string> { "culture", "work environment", "workplace", "values", "collaboration" }
                },

                // Benefits & Compensation
                new FAQ
                {
                    Question = "What benefits does Cognizant offer to employees?",
                    Answer = "Cognizant offers a comprehensive benefits package including: 1) Health Insurance (Medical, Dental, Vision), 2) Life and Disability Insurance, 3) 401(k) retirement plan with company matching, 4) Flexible Spending Accounts, 5) Paid Time Off and Holidays, 6) Parental Leave, 7) Employee Assistance Program, 8) Professional Development Programs, 9) Wellness Programs, 10) Employee Stock Purchase Plan, 11) Education Assistance, and 12) Various Employee Discounts.",
                    Category = "Benefits",
                    Keywords = new List<string> { "benefits", "insurance", "perks", "compensation", "healthcare" }
                },
                new FAQ
                {
                    Question = "How does the salary structure work at Cognizant?",
                    Answer = "Cognizant's salary structure includes base pay, variable performance bonuses, and additional benefits. The compensation package is competitive and based on factors like role, experience, skills, and location. Annual salary revisions are linked to performance reviews, and there are additional rewards for exceptional contributions and innovations.",
                    Category = "Benefits",
                    Keywords = new List<string> { "salary", "compensation", "pay", "bonus", "rewards" }
                },

                // Leave & Work-Life Balance
                new FAQ
                {
                    Question = "What is Cognizant's leave policy?",
                    Answer = "Cognizant's leave policy includes: 1) Annual Paid Time Off (increases with tenure), 2) Sick Leave, 3) Casual Leave, 4) Maternity and Paternity Leave, 5) Bereavement Leave, 6) Public Holidays, 7) Floating Holidays for cultural observances, 8) Compensatory Off for weekend work, 9) Optional Leave for personal events, and 10) Study Leave for professional development.",
                    Category = "Leave Policy",
                    Keywords = new List<string> { "leave", "vacation", "PTO", "time off", "holidays" }
                },
                new FAQ
                {
                    Question = "How does work-life balance work at Cognizant?",
                    Answer = "Cognizant supports work-life balance through: 1) Flexible working hours, 2) Hybrid work model (mix of office and remote work), 3) Work from home options based on project requirements, 4) Wellness programs and fitness initiatives, 5) Mental health support, 6) No-meeting days, 7) Respect for personal time, and 8) Employee assistance programs for personal/professional challenges.",
                    Category = "Work-Life Balance",
                    Keywords = new List<string> { "work-life balance", "flexible hours", "working hours", "hybrid", "remote work" }
                },

                // Career Development
                new FAQ
                {
                    Question = "What career growth opportunities are available at Cognizant?",
                    Answer = "Cognizant offers multiple career growth paths including: 1) Technical track (Developer → Senior → Architect), 2) Management track (Team Lead → Project Manager → Program Manager), 3) Domain Specialization, 4) Global opportunities and transfers, 5) Internal job postings, 6) Leadership development programs, 7) Mentorship programs, 8) Certification support, and 9) Regular skill assessments and career counseling.",
                    Category = "Career Development",
                    Keywords = new List<string> { "career", "growth", "promotion", "opportunities", "development" }
                },
                new FAQ
                {
                    Question = "What training programs are available for freshers?",
                    Answer = "Cognizant provides comprehensive training for freshers through 'CognizantU', including: 1) Technical bootcamps, 2) Soft skills training, 3) Project methodology training, 4) Industry-specific knowledge, 5) Tool and platform training, 6) Certification preparation, 7) Mentorship programs, 8) Role-specific training, 9) Online learning platforms access, and 10) Hands-on project experience.",
                    Category = "Training",
                    Keywords = new List<string> { "training", "learning", "development", "freshers", "programs" }
                },

                // Performance & Reviews
                new FAQ
                {
                    Question = "How does the performance review process work at Cognizant?",
                    Answer = "Cognizant's performance review process includes: 1) Quarterly goal setting and reviews, 2) Mid-year assessments, 3) Annual performance evaluations, 4) 360-degree feedback, 5) Skill assessments, 6) Project-based feedback, 7) Career development discussions, 8) Compensation reviews, and 9) Recognition programs. Performance ratings directly influence promotions and salary revisions.",
                    Category = "Performance",
                    Keywords = new List<string> { "performance", "review", "evaluation", "feedback", "appraisal" }
                },
                new FAQ
                {
                    Question = "What are the different performance ratings at Cognizant?",
                    Answer = "Cognizant uses a comprehensive rating system: 1) Exceptional Performer (EP), 2) Highly Effective Performer (HEP), 3) Effective Performer (EP), 4) Needs Improvement (NI). Ratings are based on goal achievement, competencies, innovation, and values demonstration. Each rating has specific criteria and impacts career progression differently.",
                    Category = "Performance",
                    Keywords = new List<string> { "ratings", "performance", "evaluation", "assessment" }
                },

                // Technology & Projects
                new FAQ
                {
                    Question = "What technologies does Cognizant work with?",
                    Answer = "Cognizant works with cutting-edge technologies including: 1) Cloud Platforms (AWS, Azure, GCP), 2) AI/ML/Data Science, 3) Blockchain, 4) IoT, 5) Digital Engineering, 6) Programming Languages (Java, .NET, Python, JavaScript), 7) Mobile Development, 8) DevOps tools, 9) Cybersecurity technologies, and 10) Industry-specific platforms. Employees have access to training in all these areas.",
                    Category = "Technology",
                    Keywords = new List<string> { "technology", "tools", "stack", "programming", "software" }
                },
                new FAQ
                {
                    Question = "How does project allocation work at Cognizant?",
                    Answer = "Project allocation is based on: 1) Skills and experience match, 2) Business requirements, 3) Employee preferences, 4) Career development goals, 5) Project timeline and location, 6) Current project completion, 7) Performance history, and 8) Client requirements. Employees can express interest in specific projects through the internal portal.",
                    Category = "Projects",
                    Keywords = new List<string> { "project", "allocation", "assignment", "role", "placement" }
                },

                // Workplace Policies
                new FAQ
                {
                    Question = "What is the dress code at Cognizant?",
                    Answer = "Cognizant follows a business casual dress code with variations: 1) Regular days: Smart business casual, 2) Client meetings: Formal business attire, 3) Fridays: Relaxed casual wear allowed, 4) Special events: As specified in the invitation. The code may vary by location and client site requirements. Virtual meetings require professional appearance.",
                    Category = "Workplace Policies",
                    Keywords = new List<string> { "dress code", "attire", "clothing", "formal wear" }
                },
                new FAQ
                {
                    Question = "What are Cognizant's working hours?",
                    Answer = "Standard working hours are 9 hours including breaks, typically 9 AM to 6 PM. However, timings can vary based on: 1) Project requirements, 2) Client time zones, 3) Shift arrangements, 4) Flexible work options, 5) Location specific needs. Core working hours are maintained for team collaboration, with flexibility around these hours.",
                    Category = "Workplace Policies",
                    Keywords = new List<string> { "working hours", "timing", "schedule", "shifts" }
                },

                // Office Facilities
                new FAQ
                {
                    Question = "What facilities are available in Cognizant offices?",
                    Answer = "Cognizant offices typically include: 1) Modern workspaces, 2) Cafeteria with subsidized meals, 3) Recreation areas, 4) Gym/fitness center, 5) Medical center, 6) Prayer rooms, 7) Parking facilities, 8) Transportation services, 9) Collaboration spaces, 10) Learning centers, 11) IT help desk, and 12) ATM/banking services.",
                    Category = "Facilities",
                    Keywords = new List<string> { "facilities", "office", "amenities", "infrastructure" }
                },

                // Travel & Relocation
                new FAQ
                {
                    Question = "How does Cognizant handle business travel?",
                    Answer = "Cognizant's travel policy covers: 1) Travel booking through approved channels, 2) Accommodation arrangements, 3) Daily allowances, 4) Local transportation, 5) Meal expenses, 6) Insurance coverage, 7) Emergency support, 8) Visa assistance, and 9) Post-travel claim settlement. All business travel requires proper approvals and documentation.",
                    Category = "Travel",
                    Keywords = new List<string> { "travel", "business trip", "allowance", "expenses" }
                },

                // Health & Safety
                new FAQ
                {
                    Question = "What health and safety measures does Cognizant have?",
                    Answer = "Cognizant prioritizes employee health and safety through: 1) On-site medical facilities, 2) Health insurance coverage, 3) Regular health check-ups, 4) Emergency response teams, 5) Fire safety drills, 6) Security personnel, 7) 24/7 helpline, 8) Mental health support, 9) Ergonomic workspaces, and 10) Regular safety training.",
                    Category = "Health & Safety",
                    Keywords = new List<string> { "health", "safety", "medical", "security", "emergency" }
                },

                // Additional Career & Growth Questions
                new FAQ
                {
                    Question = "How can I find mentors within Cognizant?",
                    Answer = "Cognizant offers multiple mentorship opportunities: 1) Official mentoring platform where you can find and connect with mentors, 2) Department-specific mentorship programs, 3) Networking events to meet potential mentors, 4) Women's mentoring circles, 5) Technical mentorship through project leads, 6) Career counseling sessions with senior leaders.",
                    Category = "Career Development",
                    Keywords = new List<string> { "mentor", "guidance", "career", "development", "learning" }
                },
                new FAQ
                {
                    Question = "Are there leadership roles available for technical experts?",
                    Answer = "Yes, Cognizant offers multiple technical leadership paths: 1) Technical Architect, 2) Solution Architect, 3) Technical Lead, 4) Domain Expert, 5) Innovation Lead, 6) Technical Product Owner. These roles focus on technical excellence while providing leadership opportunities without requiring a shift to management.",
                    Category = "Career Development",
                    Keywords = new List<string> { "technical leadership", "architect", "expert", "career path" }
                },
                new FAQ
                {
                    Question = "What is the process for getting a salary hike?",
                    Answer = "Salary hikes at Cognizant are determined through: 1) Annual performance reviews, 2) Promotion-linked increases, 3) Market corrections, 4) Skill-based adjustments, 5) Project-specific bonuses, 6) Certification completion rewards, 7) Special recognition awards. Performance ratings and business unit performance significantly influence the percentage.",
                    Category = "Benefits",
                    Keywords = new List<string> { "salary", "hike", "increment", "raise", "compensation" }
                },
                new FAQ
                {
                    Question = "Can I pursue higher education while working at Cognizant?",
                    Answer = "Yes, Cognizant supports higher education through: 1) Education assistance program, 2) Study leave options, 3) Flexible work arrangements, 4) Tuition reimbursement for approved courses, 5) Sabbatical options for full-time studies, 6) Partnership programs with universities, 7) Virtual learning support.",
                    Category = "Career Development",
                    Keywords = new List<string> { "education", "study", "degree", "learning" }
                },

                // Additional HR & Policy Questions
                new FAQ
                {
                    Question = "What is the policy for working overtime?",
                    Answer = "Overtime at Cognizant is managed as follows: 1) Regular tracking through time sheets, 2) Compensation through additional pay or compensatory off, 3) Prior approval required from project manager, 4) Maximum overtime limits per week/month, 5) Special handling for weekend work, 6) Different rates for holidays/weekends, 7) Project-specific overtime policies.",
                    Category = "Workplace Policies",
                    Keywords = new List<string> { "overtime", "extra hours", "compensation", "work hours" }
                },
                new FAQ
                {
                    Question = "How do I report workplace concerns or grievances?",
                    Answer = "Cognizant provides multiple channels for reporting concerns: 1) Ethics Hotline (anonymous reporting), 2) Direct HR portal, 3) Skip-level managers, 4) Employee Relations team, 5) Women's Council for gender-specific issues, 6) Anti-harassment committee, 7) Online grievance portal, 8) Regular skip-level meetings.",
                    Category = "Workplace Policies",
                    Keywords = new List<string> { "grievance", "complaints", "concerns", "reporting", "ethics" }
                },
                new FAQ
                {
                    Question = "What happens if my project ends unexpectedly?",
                    Answer = "When a project ends, Cognizant follows this process: 1) Immediate notification to affected employees, 2) Skills assessment for new project matching, 3) Access to training during bench period, 4) Regular updates on new opportunities, 5) Priority consideration for upcoming projects, 6) Skill enhancement suggestions, 7) Regular check-ins with resource managers.",
                    Category = "Projects",
                    Keywords = new List<string> { "project end", "bench", "transition", "reassignment" }
                },
                new FAQ
                {
                    Question = "Can I suggest new ideas or innovations for my project?",
                    Answer = "Absolutely! Cognizant encourages innovation through: 1) Idea Exchange platform, 2) Innovation labs, 3) Hackathons, 4) Project improvement suggestions, 5) Client innovation workshops, 6) Patent support program, 7) Innovation rewards and recognition, 8) Dedicated innovation teams in each practice.",
                    Category = "Projects",
                    Keywords = new List<string> { "innovation", "ideas", "suggestions", "improvement" }
                },

                // Additional Onboarding & Systems Questions
                new FAQ
                {
                    Question = "What is the onboarding process like at Cognizant?",
                    Answer = "Cognizant's onboarding process includes: 1) Pre-joining documentation, 2) Day 1 orientation, 3) IT systems setup, 4) HR policies introduction, 5) Team introductions, 6) Project-specific onboarding, 7) Training assignments, 8) Buddy assignment, 9) 30-60-90 day check-ins, 10) Regular feedback sessions.",
                    Category = "Onboarding",
                    Keywords = new List<string> { "onboarding", "joining", "orientation", "new hire" }
                },
                new FAQ
                {
                    Question = "How do I access Cognizant's internal tools and systems?",
                    Answer = "Access to Cognizant systems is provided through: 1) Single Sign-On (SSO) portal, 2) OneCognizant platform, 3) BE-Cognizant for learning, 4) Project-specific tools access, 5) VPN setup for remote work, 6) Mobile apps for common tools, 7) IT support for access issues.",
                    Category = "Systems",
                    Keywords = new List<string> { "access", "tools", "systems", "login", "IT" }
                },

                // Additional Diversity & International Questions
                new FAQ
                {
                    Question = "What is Cognizant's policy on diversity and inclusion?",
                    Answer = "Cognizant's diversity initiatives include: 1) Women Empowered program, 2) LGBTQ+ support network, 3) Cultural diversity celebrations, 4) Disability support services, 5) Unconscious bias training, 6) Diversity hiring goals, 7) Mentorship programs for underrepresented groups, 8) Employee resource groups.",
                    Category = "Culture",
                    Keywords = new List<string> { "diversity", "inclusion", "equality", "culture" }
                },
                new FAQ
                {
                    Question = "Are there opportunities for international assignments?",
                    Answer = "Yes, international opportunities are available through: 1) Global client projects, 2) Inter-office transfers, 3) Short-term assignments, 4) Long-term relocations, 5) Global training programs, 6) International conferences, 7) Client-site deployments. Eligibility depends on experience, skills, and visa requirements.",
                    Category = "Career Development",
                    Keywords = new List<string> { "international", "global", "travel", "overseas", "abroad" }
                },
                new FAQ
                {
                    Question = "How do I handle conflicts within my team?",
                    Answer = "Cognizant has a structured approach for handling team conflicts: 1) First discuss directly with team members involved, 2) If unresolved, escalate to immediate supervisor/team lead, 3) Seek guidance from project manager if needed, 4) HR intervention for serious issues, 5) Use skip-level meetings for sensitive matters, 6) Document all discussions and decisions, 7) Follow up to ensure resolution, 8) Use conflict resolution workshops if available.",
                    Category = "Team Management",
                    Keywords = new List<string> { "conflict", "team", "dispute", "disagreement", "resolution", "team lead", "escalation", "HR", "mediation" }
                }
            };

            context.FAQs.AddRange(faqs);
            context.SaveChanges();
        }
    }
}