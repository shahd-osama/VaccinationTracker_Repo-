using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VaccinationTracker.DAL.Models;

namespace VaccinationTracker.DAL.Data
{
    public static class DataSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            string[] roles = { "Admin", "Parent", "HealthcareProvider" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var adminEmail = "admin@tefly.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Name = "System Admin",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        public static async Task SeedAsync(AppDbContext context)
        {
            if (!await context.VaccineSideEffects.AnyAsync())
            {
                context.VaccineSideEffects.AddRange(
                    new VaccineSideEffect { Name = "Fever", Description = "Mild to moderate fever", IsCommon = true },
                    new VaccineSideEffect { Name = "Redness at injection site", Description = "Local redness", IsCommon = true },
                    new VaccineSideEffect { Name = "Fatigue", Description = "Tiredness after vaccination", IsCommon = true },
                    new VaccineSideEffect { Name = "Allergic reaction", Description = "Rare severe reaction", IsCommon = false }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.HealthcareProviders.AnyAsync())
            {
                context.HealthcareProviders.AddRange(
                    new HealthcareProvider { Name = "City Children's Hospital", Type = "Hospital", Location = "Cairo", Phone = "01000000001" },
                    new HealthcareProvider { Name = "HealthFirst Clinic", Type = "Clinic", Location = "Alexandria", Phone = "01000000002" }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Vaccines.AnyAsync())
            {
                var bcg = new Vaccine { Name = "BCG", Description = "Tuberculosis vaccine", RecommendedAge = "Birth", DosageInfo = "0.05 ml intradermal" };
                var hepB = new Vaccine { Name = "Hepatitis B", Description = "Hepatitis B vaccine", RecommendedAge = "Birth", DosageInfo = "0.5 ml IM" };
                var polio0 = new Vaccine { Name = "Polio (OPV)", Description = "Oral Polio Vaccine", RecommendedAge = "Birth", DosageInfo = "2 drops oral" };
                var penta1 = new Vaccine { Name = "Pentavalent 1", Description = "Diphtheria, Tetanus, Pertussis, Hepatitis B, Hib", RecommendedAge = "2 months", DosageInfo = "0.5 ml IM" };
                var polio2m = new Vaccine { Name = "Polio IPV/OPV", Description = "Polio vaccine - 1st dose", RecommendedAge = "2 months", DosageInfo = "Injection + Oral" };
                var penta2 = new Vaccine { Name = "Pentavalent 2", Description = "Second dose of pentavalent vaccine", RecommendedAge = "4 months", DosageInfo = "0.5 ml IM" };
                var polio4m = new Vaccine { Name = "Polio IPV/OPV", Description = "Polio vaccine - 2nd dose", RecommendedAge = "4 months", DosageInfo = "Injection + Oral" };
                var penta3 = new Vaccine { Name = "Pentavalent 3", Description = "Third dose of pentavalent vaccine", RecommendedAge = "6 months", DosageInfo = "0.5 ml IM" };
                var polio6m = new Vaccine { Name = "Polio IPV/OPV", Description = "Polio vaccine - 3rd dose", RecommendedAge = "6 months", DosageInfo = "Injection + Oral" };
                var polioBoost = new Vaccine { Name = "Polio Booster", Description = "Polio booster dose", RecommendedAge = "9 months", DosageInfo = "2 drops oral" };
                var mmr = new Vaccine { Name = "MMR", Description = "Measles, Mumps, Rubella", RecommendedAge = "12 months", DosageInfo = "0.5 ml SC" };
                var mmrBoost = new Vaccine { Name = "MMR Booster", Description = "Second dose of MMR", RecommendedAge = "18 months", DosageInfo = "0.5 ml SC" };
                var dtpBoost = new Vaccine { Name = "DTP Booster", Description = "Diphtheria, Tetanus, Pertussis booster", RecommendedAge = "18 months", DosageInfo = "0.5 ml IM" };

                context.Vaccines.AddRange(bcg, hepB, polio0, penta1, polio2m, penta2, polio4m, penta3, polio6m, polioBoost, mmr, mmrBoost, dtpBoost);
                await context.SaveChangesAsync(); // لازم يتعمل قبل الـ schedules عشان الـ IDs تتولد

                context.VaccinationSchedules.AddRange(
                    new VaccinationSchedule { VaccineID = bcg.VaccineID, AgeStage = "Birth", DoseNumber = 1 },
                    new VaccinationSchedule { VaccineID = hepB.VaccineID, AgeStage = "Birth", DoseNumber = 1 },
                    new VaccinationSchedule { VaccineID = polio0.VaccineID, AgeStage = "Birth", DoseNumber = 1 },
                    new VaccinationSchedule { VaccineID = penta1.VaccineID, AgeStage = "2 months", DoseNumber = 1 },
                    new VaccinationSchedule { VaccineID = polio2m.VaccineID, AgeStage = "2 months", DoseNumber = 2 },
                    new VaccinationSchedule { VaccineID = penta2.VaccineID, AgeStage = "4 months", DoseNumber = 2 },
                    new VaccinationSchedule { VaccineID = polio4m.VaccineID, AgeStage = "4 months", DoseNumber = 3 },
                    new VaccinationSchedule { VaccineID = penta3.VaccineID, AgeStage = "6 months", DoseNumber = 3 },
                    new VaccinationSchedule { VaccineID = polio6m.VaccineID, AgeStage = "6 months", DoseNumber = 4 },
                    new VaccinationSchedule { VaccineID = polioBoost.VaccineID, AgeStage = "9 months", DoseNumber = 5 },
                    new VaccinationSchedule { VaccineID = mmr.VaccineID, AgeStage = "12 months", DoseNumber = 1 },
                    new VaccinationSchedule { VaccineID = mmrBoost.VaccineID, AgeStage = "18 months", DoseNumber = 2 },
                    new VaccinationSchedule { VaccineID = dtpBoost.VaccineID, AgeStage = "18 months", DoseNumber = 4 }
                );
                await context.SaveChangesAsync();
            }

            if (! await context.AwarenessItems.AnyAsync())
            {
                 
                    context.AwarenessItems.AddRange(

               new Awareness
               {
                   Title = "Why Vaccines Are Safe for Your Child",
                   Category = "Vaccine Safety",
                   Status = "Published",
                   Body = "Vaccines go through years of rigorous testing before approval. " +
                          "Every ingredient is carefully reviewed for safety by international health authorities.\n\n" +
                          "Side effects, when they occur, are almost always mild — a sore arm or low fever — " +
                          "and resolve within a day or two. These minor reactions are a sign that the immune system is responding.\n\n" +
                          "The risks of not vaccinating far outweigh any discomfort from the vaccine itself. " +
                          "Diseases like measles and whooping cough can be life-threatening for infants."
               },

               new Awareness
               {
                   Title = "The Vaccination Schedule Explained",
                   Category = "Schedules",
                   Status = "Published",
                   Body = "The recommended vaccination schedule is designed to protect children " +
                          "at the ages they are most vulnerable to specific diseases.\n\n" +
                          "Newborns receive the BCG and Hepatitis B vaccines at birth because " +
                          "tuberculosis and hepatitis B can be transmitted during delivery.\n\n" +
                          "Between 2 and 6 months, the Pentavalent series protects against five diseases at once: " +
                          "diphtheria, tetanus, pertussis, hepatitis B, and Hib.\n\n" +
                          "The MMR vaccine at 12 months guards against measles, mumps, and rubella — " +
                          "all highly contagious childhood illnesses."
               },

               new Awareness
               {
                   Title = "How to Prepare Your Child for a Vaccination Visit",
                   Category = "Parent Tips",
                   Status = "Published",
                   Body = "Staying calm yourself is the most important thing you can do. " +
                          "Children pick up on parental anxiety, so a relaxed parent means a calmer child.\n\n" +
                          "Bring a favorite toy or comfort object to the appointment. " +
                          "Holding your baby skin-to-skin during the injection significantly reduces pain response.\n\n" +
                          "After the visit, monitor for fever and offer extra fluids. " +
                          "A mild fever under 38.5°C does not require medication unless your child seems uncomfortable. " +
                          "Contact your doctor if fever exceeds 39°C or persists beyond 48 hours."
               },

               new Awareness
               {
                   Title = "Herd Immunity: Protecting Those Who Cannot Be Vaccinated",
                   Category = "Public Health",
                   Status = "Published",
                   Body = "Some children cannot receive vaccines — newborns under a certain age, " +
                          "children with severe allergies, or those undergoing chemotherapy.\n\n" +
                          "When the majority of a community is vaccinated, the pathogen cannot spread easily, " +
                          "which indirectly protects those who are vulnerable. This is called herd immunity.\n\n" +
                          "For measles, at least 95% of the population must be immune to prevent outbreaks. " +
                          "When vaccination rates drop even slightly, we see the return of diseases " +
                          "that were nearly eliminated."
               },

               new Awareness
               {
                   Title = "Common Myths About Vaccines — Debunked",
                   Category = "Myth Busting",
                   Status = "Published",
                   Body = "Myth: Vaccines cause autism.\n\n" +
                          "Fact: This claim originated from a 1998 study that was later fully retracted. " +
                          "Dozens of large-scale studies involving millions of children have found no link.\n\n" +
                          "Myth: Natural immunity is better than vaccine-acquired immunity.\n\n" +
                          "Fact: Natural infection often carries serious risks — complications, hospitalization, " +
                          "or death — that vaccines avoid entirely.\n\n" +
                          "Myth: Too many vaccines overwhelm the immune system.\n\n" +
                          "Fact: A child's immune system handles thousands of antigens daily. " +
                          "The antigens in all scheduled vaccines combined represent a tiny fraction of that load."
               },

               new Awareness
               {
                   Title = "Recognizing Adverse Reactions: What Is Normal vs. What Needs Attention",
                   Category = "Vaccine Safety",
                   Status = "Published",
                   Body = "Normal reactions include redness or swelling at the injection site, " +
                          "mild fever (under 38.5°C), fussiness, and drowsiness. These typically pass within 48 hours.\n\n" +
                          "Seek medical attention immediately if your child develops a high fever above 40°C, " +
                          "persistent crying lasting more than 3 hours, seizures, " +
                          "or any signs of an allergic reaction such as difficulty breathing or swelling of the face.\n\n" +
                          "Severe allergic reactions to vaccines are extremely rare — roughly 1 to 2 cases per million doses. " +
                          "Clinics keep epinephrine on hand for this reason and typically observe children for 15 minutes post-vaccination."
               }

           );
                    await context.SaveChangesAsync();

                }

                if (!await context.HealthcareProviders.AnyAsync())
                {
                    context.HealthcareProviders.AddRange(
                        // --- Cairo / القاهرة ---
                        new HealthcareProvider
                        {
                            Name = "مستشفى الأطفال الجامعي - القاهرة",
                            Type = "Hospital",
                            Location = "مدينة نصر، القاهرة",
                            Phone = "+202 1234 5678",
                            Email = "info@cairochildren.edu.eg",
                            Specialties = "طب الأطفال، حديثي الولادة، جراحة الأطفال، المناعة",
                            WorkingHours = "24/7 - الطوارئ متاحة على مدار الساعة",
                            Description = "أكبر مستشفى جامعي للأطفال في مصر، يضم أحدث الأجهزة الطبية وفريق متخصص من الأساتذة."
                        },
                        new HealthcareProvider
                        {
                            Name = "مستشفى السلام الدولي للأطفال",
                            Type = "Hospital",
                            Location = "مصر الجديدة، القاهرة",
                            Phone = "+202 2345 6789",
                            Email = "contact@alsalamhospital.eg",
                            Specialties = "طب الأطفال، التطعيمات، علاج الحساسية، أمراض الصدر",
                            WorkingHours = "السبت - الخميس: 9 ص - 9 م، الجمعة: مغلق",
                            Description = "مستشفى متخصص في رعاية الأطفال مع قسم تطعيمات معتمد من وزارة الصحة."
                        },
                        new HealthcareProvider
                        {
                            Name = "مركز النيل للتطعيمات",
                            Type = "Clinic",
                            Location = "الزمالك، القاهرة",
                            Phone = "+202 3456 7890",
                            Email = "info@nilevaccine.com",
                            Specialties = "تطعيمات الأطفال والكبار، شهادات السفر، اللقاحات الموسمية",
                            WorkingHours = "السبت - الأربعاء: 10 ص - 6 م، الخميس: 10 ص - 2 م",
                            Description = "مركز متخصص في التطعيمات الوقائية للأطفال والمسافرين، يقدم جميع اللقاحات المعتمدة."
                        },
                        new HealthcareProvider
                        {
                            Name = "عيادات دار الطب الحديث",
                            Type = "Clinic",
                            Location = "المهندسين، القاهرة",
                            Phone = "+202 4567 8901",
                            Email = "booking@modernmed.eg",
                            Specialties = "طب الأسرة، تطعيمات الأطفال، متابعة النمو",
                            WorkingHours = "السبت - الخميس: 11 ص - 8 م",
                            Description = "عيادات متخصصة تقدم خدمات التطعيم للأطفال من الولادة حتى المراهقة."
                        },

                        // --- Alexandria / الإسكندرية ---
                        new HealthcareProvider
                        {
                            Name = "مستشفى الإسكندرية الجامعي للأطفال",
                            Type = "Hospital",
                            Location = "المنشية، الإسكندرية",
                            Phone = "+203 5678 9012",
                            Email = "alexchildren@alexmed.edu.eg",
                            Specialties = "طب الأطفال، جراحة الأطفال، العناية المركزة، العلاج الطبيعي",
                            WorkingHours = "24/7 - الطوارئ تعمل طوال الوقت",
                            Description = "مستشفى حكومي تعليمي يقدم رعاية شاملة للأطفال."
                        },
                        new HealthcareProvider
                        {
                            Name = "مركز الإسكندرية للتطعيمات الوقائية",
                            Type = "Clinic",
                            Location = "سموحة، الإسكندرية",
                            Phone = "+203 6789 0123",
                            Email = "alexvax@outlook.com",
                            Specialties = "تطعيمات الأطفال الروتينية، لقاحات السفر، الأنفلونزا",
                            WorkingHours = "السبت - الأربعاء: 9 ص - 5 م، الخميس: 9 ص - 1 م",
                            Description = "مركز معتمد لتوفير كافة اللقاحات المدرجة في الجدول المصري للتطعيمات."
                        },

                        // --- Giza / الجيزة ---
                        new HealthcareProvider
                        {
                            Name = "مستشفى الجيزة التخصصي للأطفال",
                            Type = "Hospital",
                            Location = "الدقي، الجيزة",
                            Phone = "+202 7890 1234",
                            Email = "giza.specialized@med.eg",
                            Specialties = "طب الأطفال، الحساسية والمناعة، أمراض الجهاز الهضمي",
                            WorkingHours = "24/7",
                            Description = "مستشفى متخصص في الأمراض الصعبة والنادرة للأطفال."
                        },
                        new HealthcareProvider
                        {
                            Name = "مركز الهرم الصحي",
                            Type = "Health Center",
                            Location = "الهرم، الجيزة",
                            Phone = "+202 8901 2345",
                            Email = "pyramidshealth@gmail.com",
                            Specialties = "تطعيمات روتينية، متابعة أطفال، توعية صحية",
                            WorkingHours = "السبت - الخميس: 8 ص - 8 م",
                            Description = "مركز صحي يخدم منطقة الهرم والمنيب، يوفر تطعيمات مجانية وفق برنامج وزارة الصحة."
                        },

                        // --- Other Governorates / محافظات أخرى ---
                        new HealthcareProvider
                        {
                            Name = "مستشفى طنطا الجامعي للأطفال",
                            Type = "Hospital",
                            Location = "طنطا، الغربية",
                            Phone = "+2040 1234567",
                            Email = "tantachildren@tanta.edu.eg",
                            Specialties = "طب الأطفال، أمراض الدم، زراعة النخاع",
                            WorkingHours = "24/7",
                            Description = "أكبر مستشفى في الدلتا لتقديم خدمات متقدمة للأطفال."
                        },
                        new HealthcareProvider
                        {
                            Name = "مركز المنصورة للتطعيمات",
                            Type = "Clinic",
                            Location = "المنصورة، الدقهلية",
                            Phone = "+2050 2345678",
                            Email = "mansuravaccine@hotmail.com",
                            Specialties = "تطعيمات الأطفال، شهادات التطعيم للمدارس",
                            WorkingHours = "السبت - الأربعاء: 10 ص - 4 م، الخميس: 10 ص - 12 م",
                            Description = "مركز خاص يقدم تطعيمات معتمدة بأسعار مخفضة."
                        },
                        new HealthcareProvider
                        {
                            Name = "مستشفى أسيوط الجامعي للأطفال",
                            Type = "Hospital",
                            Location = "أسيوط، صعيد مصر",
                            Phone = "+2088 3456789",
                            Email = "assuitchildren@aun.edu.eg",
                            Specialties = "طب الأطفال العام، جراحة الأطفال، المناظير",
                            WorkingHours = "24/7 - الخدمات الطبية مستمرة",
                            Description = "مستشفى مرجعي لصعيد مصر في رعاية الأطفال."
                        },
                        new HealthcareProvider
                        {
                            Name = "مركز بورسعيد للتطعيمات",
                            Type = "Clinic",
                            Location = "بورسعيد، حي العرب",
                            Phone = "+2066 4567890",
                            Email = "portsaidvax@hotmail.com",
                            Specialties = "تطعيمات روتينية، لقاحات السفر للموانئ",
                            WorkingHours = "السبت - الخميس: 9 ص - 3 م",
                            Description = "يخدم العاملين في قناة السويس وأسرهم."
                        },
                        new HealthcareProvider
                        {
                            Name = "عيادات سما للأطفال",
                            Type = "Clinic",
                            Location = "الشيخ زايد، الجيزة",
                            Phone = "+202 12345678",
                            Email = "sama.clinic@outlook.com",
                            Specialties = "طب الأطفال، تطعيمات، تغذية علاجية",
                            WorkingHours = "السبت - الأربعاء: 11 ص - 8 م",
                            Description = "عيادة خاصة فاخرة تقدم أفضل رعاية طبية للأطفال في الشيخ زايد."
                        },
                        new HealthcareProvider
                        {
                            Name = "مستشفى مصر الدولي للأطفال",
                            Type = "Hospital",
                            Location = "التجمع الخامس، القاهرة الجديدة",
                            Phone = "+202 23456789",
                            Email = "info@misrinternational.com",
                            Specialties = "طب الأطفال بجميع التخصصات الفرعية، الطوارئ، الحروق",
                            WorkingHours = "24/7",
                            Description = "مستشفى على أعلى مستوى يخدم العاصمة الإدارية الجديدة والتجمع الخامس."
                        },
                        new HealthcareProvider
                        {
                            Name = "مركز الفتح الصحي - مدينة نصر",
                            Type = "Health Center",
                            Location = "مدينة نصر، القاهرة",
                            Phone = "+202 34567890",
                            Email = "alfateh.health@gmail.com",
                            Specialties = "تطعيمات أطفال، رعاية الأمومة والطفولة",
                            WorkingHours = "السبت - الخميس: 8 ص - 6 م",
                            Description = "مركز حكومي يقدم خدمات التطعيم المجانية."
                        },
                        new HealthcareProvider
                        {
                            Name = "عيادات دريم لاند الطبية",
                            Type = "Clinic",
                            Location = "دريم لاند، 6 أكتوبر",
                            Phone = "+202 45678901",
                            Email = "dreamland.medical@yahoo.com",
                            Specialties = "تطعيمات أطفال، طب الأسرة، أسنان الأطفال",
                            WorkingHours = "السبت - الخميس: 2 م - 10 م",
                            Description = "مجمع عيادات متكامل يضم أطباء أطفال متخصصين في التطعيمات."
                        },
                        new HealthcareProvider
                        {
                            Name = "مستشفى النيل بدراوي",
                            Type = "Hospital",
                            Location = "الزقازيق، الشرقية",
                            Phone = "+2055 5678901",
                            Email = "badrawy.nile@med.eg",
                            Specialties = "طب الأطفال، الحضانات، العناية المركزة",
                            WorkingHours = "24/7",
                            Description = "مستشفى خاص مجهز بأحدث أجهزة الحضانة والعناية المركزة للأطفال حديثي الولادة."
                        },
                        new HealthcareProvider
                        {
                            Name = "مركز الإسماعيلية الصحي",
                            Type = "Health Center",
                            Location = "الإسماعيلية، حي السلام",
                            Phone = "+2064 6789012",
                            Email = "ismailia.health@mohealth.gov.eg",
                            Specialties = "تطعيمات روتينية، برامج صحة الطفل",
                            WorkingHours = "السبت - الخميس: 8 ص - 2 م",
                            Description = "وحدة صحية تابعة لوزارة الصحة تقدم التطعيمات الإجبارية والمجانية."
                        },
                        new HealthcareProvider
                        {
                            Name = "عيادات حياة كريمة - بني سويف",
                            Type = "Clinic",
                            Location = "بني سويف، حي النيل",
                            Phone = "+2082 7890123",
                            Email = "hayakarima.benisuef@gmail.com",
                            Specialties = "تطعيمات الأطفال، توعية صحية",
                            WorkingHours = "السبت - الخميس: 9 ص - 4 م",
                            Description = "عيادة متنقلة ومقر ثابت ضمن مبادرة حياة كريمة لتقديم خدمات صحية مجانية."
                        },
                        new HealthcareProvider
                        {
                            Name = "مستشفى المنيا التخصصي للأطفال",
                            Type = "Hospital",
                            Location = "المنيا، مدينة المنيا الجديدة",
                            Phone = "+2086 8901234",
                            Email = "minia.children@med.eg",
                            Specialties = "طب الأطفال، جراحة الأطفال التجميلية، الجهاز الهضمي",
                            WorkingHours = "24/7",
                            Description = "مستشفى يخدم محافظات جنوب الصعيد ويقدم تطعيمات شاملة."
                        },
                        new HealthcareProvider
                        {
                            Name = "مركز سوهاج للتطعيمات",
                            Type = "Clinic",
                            Location = "سوهاج، حي شرق",
                            Phone = "+2093 9012345",
                            Email = "sohagvaccine@hotmail.com",
                            Specialties = "تطعيمات الأطفال والكبار، لقاحات الحج والعمرة",
                            WorkingHours = "السبت - الخميس: 9 ص - 5 م",
                            Description = "مركز تطعيمات معتمد لخدمة أهالي سوهاج وقنا."
                        },
                        new HealthcareProvider
                        {
                            Name = "مستشفى قنا العام للأطفال",
                            Type = "Hospital",
                            Location = "قنا، مدينة قنا",
                            Phone = "+2096 0123456",
                            Email = "qena.children@yahoo.com",
                            Specialties = "طب الأطفال، الحضانات، الطوارئ",
                            WorkingHours = "24/7 - قسم الطوارئ مفتوح دائماً",
                            Description = "مستشفى حكومي رئيسي في جنوب الصعيد يقدم تطعيمات الطوارئ والروتينية."
                        }
                    );
                    await context.SaveChangesAsync();
                }
            }
        }
    }
 