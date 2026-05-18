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
                var mmr = new Vaccine { Name = "MMR", Description = "Measles, Mumps, Rubella", RecommendedAge = "12 months", DosageInfo = "0.5 ml SC" };
                context.Vaccines.AddRange(bcg, hepB, mmr);
                await context.SaveChangesAsync();

                context.VaccinationSchedules.AddRange(
                    new VaccinationSchedule { VaccineID = bcg.VaccineID, AgeStage = "Birth", DoseNumber = 1 },
                    new VaccinationSchedule { VaccineID = hepB.VaccineID, AgeStage = "Birth", DoseNumber = 1 },
                    new VaccinationSchedule { VaccineID = hepB.VaccineID, AgeStage = "2 months", DoseNumber = 2 },
                    new VaccinationSchedule { VaccineID = hepB.VaccineID, AgeStage = "6 months", DoseNumber = 3 },
                    new VaccinationSchedule { VaccineID = mmr.VaccineID, AgeStage = "12 months", DoseNumber = 1 }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.AwarenessItems.AnyAsync())
            {
                if (!await context.AwarenessItems.AnyAsync())
                {
                    context.AwarenessItems.AddRange(
                        new Awareness
                        {
                            Title = "أهمية التطعيمات: حماية الأطفال من الأمراض المعدية",
                            Body = "التطعيمات هي واحدة من أعظم إنجازات الصحة العامة. فهي تحمي الأطفال من أمراض خطيرة مثل شلل الأطفال والحصبة والتهاب الكبد الوبائي. عندما يتم تطعيم نسبة كبيرة من المجتمع، يحدث ما يسمى 'مناعة القطيع'، مما يحمي حتى غير القادرين على التطعيم لأسباب طبية. من الضروري اتباع الجدول الوطني للتطعيمات بدقة لضمان أفضل حماية للطفل.",
                            Category = "Vaccine Safety",
                            Tags = "importance,herd immunity,prevention",
                            Status = "Published",
                            MediaUrl = "/images/vaccine-importance.jpg" // اختياري
                        },
                        new Awareness
                        {
                            Title = "جدول التطعيمات الأساسي للأطفال في السنة الأولى",
                            Body = "يبدأ جدول التطعيمات من الولادة: \n- عند الولادة: BCG (ضد السل) والجرعة الأولى من Hepatitis B.\n- عمر شهرين: الجرعة الثانية من Hepatitis B و Rotavirus و Pentavalent (الخماسي).\n- عمر 4 أشهر: الجرعة الثانية من الخماسي و Rotavirus.\n- عمر 6 أشهر: الجرعة الثالثة من Hepatitis B والخماسي.\n- عمر 9 أشهر: MMR (الحصبة والنكاف والحصبة الألمانية).\n- عمر 12 شهراً: الجرعة المنشطة للخماسي والجرعة الثانية من MMR.\nالالتزام بهذه الجدول يضمن مناعة قوية ضد الأمراض الخطيرة.",
                            Category = "Schedules",
                            Tags = "schedule,newborn,vaccination calendar",
                            Status = "Published"
                        },
                        new Awareness
                        {
                            Title = "الآثار الجانبية الشائعة للتطعيمات وكيفية التعامل معها",
                            Body = "معظم الآثار الجانبية للتطعيمات تكون بسيطة وتختفي خلال أيام: \n- احمرار أو تورم في مكان الحقنة: يمكن وضع كمادات باردة.\n- حمى خفيفة: يمكن استخدام خافض حرارة مناسب للطفل (مثل الباراسيتامول) بعد استشارة الطبيب.\n- البكاء أو التهيج: احتضان الطفل والرضاعة الطبيعية أو الزجاجة قد تهدئه.\n- النعاس أو فقدان الشهية: طبيعي لمدة 24 ساعة. \nإذا استمرت الأعراض لأكثر من 48 ساعة أو ظهرت علامات حساسية شديدة (صعوبة تنفس، تورم الوجه) يجب التوجه للطوارئ فوراً.",
                            Category = "Side Effects",
                            Tags = "side effects,fever,redness,safety",
                            Status = "Published"
                        },
                        new Awareness
                        {
                            Title = "خرافات شائعة حول التطعيمات وحقائقها العلمية",
                            Body = "❌ خرافة: التطعيمات تسبب التوحد.\n✅ حقيقة: دراسات ضخمة على ملايين الأطفال أثبتت عدم وجود أي صلة بين التطعيمات (خاصة MMR) والتوحد. الدراسة المزيفة التي نشرت عام 1998 تم سحبها بالكامل.\n\n❌ خرافة: التطعيمات تحتوي على مواد سامة.\n✅ حقيقة: المواد الحافظة (مثل الثيميروسال) موجودة بكميات ضئيلة جداً وآمنة، وقد تم إزالتها من معظم اللقاحات.\n\n❌ خرافة: المناعة الطبيعية أفضل من التطعيم.\n✅ حقيقة: المناعة الطبيعية تأتي بعد الإصابة بالمرض، وهذا قد يؤدي إلى مضاعفات خطيرة أو الوفاة. التطعيم يمنح مناعة آمنة دون المخاطرة بالمرض.\n\n❌ خرافة: كثرة التطعيمات تثقل جهاز المناعة.\n✅ حقيقة: جهاز المناعة لدى الطفل يواجه آلاف الميكروبات يومياً. اللقاحات لا تشكل سوى جزء بسيط جداً من هذا الحمل.",
                            Category = "Myths & Facts",
                            Tags = "myths,autism,vaccine safety",
                            Status = "Published"
                        },
                        new Awareness
                        {
                            Title = "نصائح قبل وبعد تطعيم طفلك",
                            Body = "**قبل التطعيم:**\n- تأكد من أن الطفل ليس لديه حمى شديدة أو مرض حاد.\n- ألبس الطفل ملابس خفيفة تسمح بسهولة الوصول إلى الفخذ.\n- أحضر سجل التطعيمات.\n\n**أثناء التطعيم:**\n- حاول تهدئة الطفل بالاحتضان أو اللهاية.\n- يمكن إعطاء جرعة من الباراسيتامول بعد استشارة الطبيب إذا كان الطفل يعاني من ألم شديد سابقاً.\n\n**بعد التطعيم:**\n- راقب مكان الحقن: احمرار خفيف طبيعي.\n- قدم سوائل إضافية إذا ارتفعت الحرارة.\n- اتصل بالطبيب إذا ظهرت أعراض غير متوقعة مثل ارتفاع حرارة فوق 40°م أو تشنجات.",
                            Category = "Parenting Tips",
                            Tags = "tips,before vaccination,after vaccination",
                            Status = "Published"
                        },
                        new Awareness
                        {
                            Title = "فوائد لقاح فيروس الروتا (Rotavirus) للأطفال",
                            Body = "فيروس الروتا هو السبب الرئيسي للإسهال الحاد والجفاف لدى الرضع والأطفال الصغار. لقاح الروتا يُعطى عن طريق الفم في عمر 2 و4 أشهر (حسب النوع). فوائده:\n- يقي من الإسهال الشديد بنسبة تصل إلى 90%.\n- يقلل من حالات الاستشفاء بسبب الجفاف.\n- آمن وفعال، وآثاره الجانبية بسيطة (تهيج بسيط أو إسهال خفيف).\nيُنصح بإعطائه ضمن الجدول الوطني للقاحات.",
                            Category = "Vaccine Specific",
                            Tags = "rotavirus,diarrhea,oral vaccine",
                            Status = "Published"
                        }
                    );
                    await context.SaveChangesAsync();
                }
                //context.AwarenessItems.AddRange(
                //    new Awareness { Title = "Why Vaccines Matter", Body = "Vaccines protect your child and the community.", Category = "Vaccine Safety", Tags = "safety,children", Status = "Published" },
                //    new Awareness { Title = "Vaccination Schedule Guide", Body = "Follow the recommended schedule for full protection.", Category = "Schedules", Tags = "schedule,doses", Status = "Published" }
                //);
                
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