using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PoliceMitraBlog.Models;

namespace PoliceMitraBlog.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique index on Slug for SEO-friendly URLs
        modelBuilder.Entity<Post>()
            .HasIndex(p => p.Slug)
            .IsUnique();

        // Seed categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "सायबर जागरूकता" },
            new Category { Id = 2, Name = "कायदे" },
            new Category { Id = 3, Name = "FIR मार्गदर्शन" }
        );

        // Seed sample Marathi blog posts
        modelBuilder.Entity<Post>().HasData(
            new Post
            {
                Id = 1,
                Title = "BNSS म्हणजे काय?",
                Slug = "bnss-mhanje-kay",
                MetaDescription = "भारतीय नागरिक सुरक्षा संहिता (BNSS) बद्दल संपूर्ण माहिती — CrPC ची नवीन बदली.",
                Content = """
                    भारतीय नागरिक सुरक्षा संहिता (BNSS) ही CrPC ची जागा घेणारी नवीन फौजदारी प्रक्रिया संहिता आहे.
                    BNSS 2023 मध्ये अनेक महत्त्वाचे बदल करण्यात आले आहेत. यामध्ये इलेक्ट्रॉनिक FIR दाखल करण्याची
                    तरतूद, व्हिडिओ कॉन्फरन्सिंगद्वारे साक्ष नोंदवण्याची सुविधा, आणि फॉरेन्सिक तपासणीची अनिवार्यता
                    यांचा समावेश आहे. पोलिसांना 90 दिवसांत चार्जशीट दाखल करणे बंधनकारक केले आहे. नागरिकांना
                    Zero FIR कोणत्याही पोलीस स्टेशनमध्ये दाखल करता येतो. हा कायदा 1 जुलै 2024 पासून लागू झाला आहे.
                    """,
                Author = "पोलीस मित्र टीम",
                CreatedDate = new DateTime(2024, 7, 1, 0, 0, 0, DateTimeKind.Unspecified),
                CategoryId = 2
            },
            new Post
            {
                Id = 2,
                Title = "65B Certificate कसे तयार करावे?",
                Slug = "65b-certificate-kase-tayar-karave",
                MetaDescription = "भारतीय साक्ष अधिनियम कलम 65B प्रमाणपत्र तयार करण्याची संपूर्ण प्रक्रिया.",
                Content = """
                    भारतीय साक्ष अधिनियम कलम 65B अंतर्गत इलेक्ट्रॉनिक पुराव्यांसाठी प्रमाणपत्र आवश्यक आहे.
                    हे प्रमाणपत्र तयार करताना खालील मुद्दे लक्षात ठेवा:

                    1. इलेक्ट्रॉनिक रेकॉर्ड कोणत्या डिव्हाइसवरून तयार झाला ते नमूद करा.
                    2. डिव्हाइस नियमित वापरात होते हे सिद्ध करा.
                    3. डेटा योग्यरित्या कॉपी केला गेला हे प्रमाणित करा.
                    4. प्रमाणपत्रावर जबाबदार व्यक्तीची स्वाक्षरी आवश्यक आहे.

                    WhatsApp चॅट, ईमेल, CCTV फुटेज, किंवा कोणताही डिजिटल पुरावा न्यायालयात
                    सादर करण्यासाठी 65B प्रमाणपत्र अनिवार्य आहे.
                    """,
                Author = "सायबर सेल अधिकारी",
                CreatedDate = new DateTime(2024, 8, 15, 0, 0, 0, DateTimeKind.Unspecified),
                CategoryId = 1
            },
            new Post
            {
                Id = 3,
                Title = "IP Address कसा ट्रेस करतात?",
                Slug = "ip-address-kasa-trace-kartat",
                MetaDescription = "सायबर गुन्ह्यांमध्ये IP Address ट्रेसिंग कसे होते — संपूर्ण प्रक्रिया.",
                Content = """
                    सायबर गुन्ह्यांच्या तपासात IP Address ट्रेसिंग हे अत्यंत महत्त्वाचे तंत्र आहे.

                    IP Address ट्रेसिंगची प्रक्रिया:
                    1. गुन्ह्याशी संबंधित वेबसाइट/सर्व्हरचे लॉग मिळवा.
                    2. ISP (Internet Service Provider) कडून माहिती मागवा.
                    3. कोर्ट ऑर्डर किंवा कायदेशीर नोटीस पाठवा.
                    4. ISP IP Address कोणत्या ग्राहकाला दिला होता ते कळवतो.
                    5. VPN वापरलेला असल्यास VPN प्रोव्हायडरकडून माहिती मागवा.

                    सावधान: VPN आणि Proxy वापरल्यास ट्रेसिंग कठीण होते, पण अशक्य नाही.
                    पोलिसांकडे आंतरराष्ट्रीय सहकार्य करण्याचे अधिकार आहेत.
                    """,
                Author = "सायबर क्राइम विभाग",
                CreatedDate = new DateTime(2024, 9, 1, 0, 0, 0, DateTimeKind.Unspecified),
                CategoryId = 1
            }
        );
    }
}
