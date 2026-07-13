namespace CodeNest;

public class LanguageService
{
    private readonly AppState _appState;

    // All UI strings organized by key, then by language code
    private readonly Dictionary<string, Dictionary<string, string>> _translations = new()
    {
        // Navbar
        ["nav.home"] = new() { ["en"] = "Home", ["ar"] = "الرئيسية", ["fr"] = "Accueil" },
        ["nav.about"] = new() { ["en"] = "About", ["ar"] = "حول", ["fr"] = "À propos" },
        ["nav.experience"] = new() { ["en"] = "Experience", ["ar"] = "الخبرة", ["fr"] = "Expérience" },
        ["nav.videos"] = new() { ["en"] = "Videos & Courses", ["ar"] = "مقاطع ودورات", ["fr"] = "Vidéos & Cours" },
        ["nav.contact"] = new() { ["en"] = "Contact", ["ar"] = "تواصل", ["fr"] = "Contact" },

        // Hero
        ["hero.greeting"] = new() { ["en"] = "Welcome to", ["ar"] = "مرحباً في", ["fr"] = "Bienvenue à" },
        ["hero.tagline"] = new() { ["en"] = "Code. Learn. Build.", ["ar"] = "برمج. تعلم. ابنِ.", ["fr"] = "Codez. Apprenez. Construisez." },
        ["hero.subtitle"] = new() {
            ["en"] = "A space for developers to grow, learn, and create amazing things.",
            ["ar"] = "مساحة للمطورين للنمو والتعلم وبناء أشياء رائعة.",
            ["fr"] = "Un espace pour les développeurs pour grandir, apprendre et créer des choses incroyables."
        },
        ["hero.explore"] = new() { ["en"] = "Explore", ["ar"] = "استكشف", ["fr"] = "Explorer" },
        ["hero.contact"] = new() { ["en"] = "Contact Me", ["ar"] = "تواصل معي", ["fr"] = "Me contacter" },

        // About
        ["about.title"] = new() { ["en"] = "About CodeNest", ["ar"] = "حول CodeNest", ["fr"] = "À propos de CodeNest" },
        ["about.what.title"] = new() { ["en"] = "What is CodeNest?", ["ar"] = "ما هو CodeNest؟", ["fr"] = "Qu'est-ce que CodeNest?" },
        ["about.what.desc"] = new() {
            ["en"] = "CodeNest is a personal brand and learning platform created by Khedidja Mekhatria — a passionate developer dedicated to sharing knowledge, tutorials, and projects with the community.",
            ["ar"] = "CodeNest هو علامة شخصية ومنصة تعليمية أنشأتها خديجة مخاطرية — مطورة شغوفة مكرّسة لمشاركة المعرفة والدروس والمشاريع مع المجتمع.",
            ["fr"] = "CodeNest est une marque personnelle et une plateforme d'apprentissage créée par Khedidja Mekhatria — une développeuse passionnée dédiée à partager des connaissances, tutoriels et projets avec la communauté."
        },
        ["about.why.title"] = new() { ["en"] = "Why the name \"CodeNest\"?", ["ar"] = "لماذا اسم \"CodeNest\"؟", ["fr"] = "Pourquoi le nom \"CodeNest\"?" },
        ["about.why.desc"] = new() {
            ["en"] = "Just like a nest is a safe, nurturing place where birds grow and take flight — CodeNest is designed to be a warm, welcoming space where developers of all levels can grow their skills and take flight in their careers.",
            ["ar"] = "تماماً كما أن العش هو مكان آمن ورعاية حيث تنمو الطيور وتنطلق — صُمّم CodeNest ليكون مساحة دافئة ومرحّبة حيث يمكن للمطورين من جميع المستويات تطوير مهاراتهم والانطلاق في مسيرتهم المهنية.",
            ["fr"] = "Tout comme un nid est un endroit sûr et nourricier où les oiseaux grandissent et s'envolent — CodeNest est conçu pour être un espace chaleureux et accueillant où les développeurs de tous niveaux peuvent développer leurs compétences."
        },
        ["about.mission.title"] = new() { ["en"] = "Mission & Goals", ["ar"] = "الرسالة والأهداف", ["fr"] = "Mission & Objectifs" },
        ["about.mission.desc"] = new() {
            ["en"] = "To guide beginners on their web development journey with clear, simple explanations and hands-on projects.",
            ["ar"] = "توجيه المبتدئين في رحلة تطوير الويب لديهم مع شروحات بسيطة وواضحة ومشاريع عملية.",
            ["fr"] = "Guider les débutants dans leur parcours de développement web avec des explications claires et des projets pratiques."
        },

        // Experience
        ["experience.title"] = new() { ["en"] = "Skills & Experience", ["ar"] = "المهارات والخبرة", ["fr"] = "Compétences & Expérience" },
        ["experience.subtitle"] = new() {
            ["en"] = "Technologies and tools I work with",
            ["ar"] = "التقنيات والأدوات التي أعمل بها",
            ["fr"] = "Technologies et outils avec lesquels je travaille"
        },

        // Videos
        ["videos.title"] = new() { ["en"] = "Videos & Courses", ["ar"] = "مقاطع ودورات", ["fr"] = "Vidéos & Cours" },
        ["videos.subtitle"] = new() {
            ["en"] = "Learn through practical video tutorials and structured courses",
            ["ar"] = "تعلم من خلال دروس فيديو عملية ودورات منظمة",
            ["fr"] = "Apprenez grâce à des tutoriels vidéo pratiques et des cours structurés"
        },
        ["videos.section"] = new() { ["en"] = "Latest Videos", ["ar"] = "أحدث المقاطع", ["fr"] = "Dernières Vidéos" },
        ["videos.comingsoon"] = new() { ["en"] = "Coming Soon", ["ar"] = "قريباً", ["fr"] = "Bientôt disponible" },
        ["courses.section"] = new() { ["en"] = "Courses", ["ar"] = "الدورات", ["fr"] = "Cours" },
        ["comments.title"] = new() { ["en"] = "Comments", ["ar"] = "التعليقات", ["fr"] = "Commentaires" },
        ["comments.placeholder"] = new() { ["en"] = "Write a comment...", ["ar"] = "اكتب تعليقاً...", ["fr"] = "Écrire un commentaire..." },
        ["comments.name"] = new() { ["en"] = "Your name", ["ar"] = "اسمك", ["fr"] = "Votre nom" },
        ["comments.submit"] = new() { ["en"] = "Submit", ["ar"] = "أرسل", ["fr"] = "Envoyer" },
        ["comments.nocomments"] = new() { ["en"] = "No comments yet. Be the first!", ["ar"] = "لا توجد تعليقات بعد. كن الأول!", ["fr"] = "Pas encore de commentaires. Soyez le premier!" },
        ["comments.replyto"] = new() { ["en"] = "Reply to", ["ar"] = "رد على", ["fr"] = "Répondre à" },
        ["comments.like"] = new() { ["en"] = "Like", ["ar"] = "اعجبني", ["fr"] = "J'aime" },

        // Contact
        ["contact.title"] = new() { ["en"] = "Get in Touch", ["ar"] = "تواصل معي", ["fr"] = "Prendre Contact" },
        ["contact.subtitle"] = new() {
            ["en"] = "Have a question or want to collaborate? I'd love to hear from you.",
            ["ar"] = "هل لديك سؤال أو تريد التعاون؟ أود سماعك.",
            ["fr"] = "Vous avez une question ou souhaitez collaborer ? J'adorerais vous entendre."
        },
        ["contact.name"] = new() { ["en"] = "Full Name", ["ar"] = "الاسم الكامل", ["fr"] = "Nom complet" },
        ["contact.email"] = new() { ["en"] = "Email Address", ["ar"] = "البريد الإلكتروني", ["fr"] = "Adresse e-mail" },
        ["contact.message"] = new() { ["en"] = "Message", ["ar"] = "الرسالة", ["fr"] = "Message" },
        ["contact.send"] = new() { ["en"] = "Send Message", ["ar"] = "أرسل الرسالة", ["fr"] = "Envoyer le message" },
        ["contact.success"] = new() { ["en"] = "Message sent! Thank you.", ["ar"] = "تم إرسال رسالتك! شكراً.", ["fr"] = "Message envoyé! Merci." },
        ["contact.location"] = new() { ["en"] = "Algeria", ["ar"] = "الجزائر", ["fr"] = "Algérie" },
        ["contact.follow"] = new() { ["en"] = "Follow Me", ["ar"] = "تابعني", ["fr"] = "Suivez-moi" },

        // Footer
        ["footer.rights"] = new() { ["en"] = "All rights reserved.", ["ar"] = "جميع الحقوق محفوظة.", ["fr"] = "Tous droits réservés." },
        ["footer.made"] = new() { ["en"] = "Made with", ["ar"] = "صُنع بـ", ["fr"] = "Fait avec" },
        ["footer.by"] = new() { ["en"] = "by Khedidja Mekhatria", ["ar"] = "بواسطة خديجة مخاطرية", ["fr"] = "par Khedidja Mekhatria" },

        // Theme
        ["theme.dark"] = new() { ["en"] = "Dark", ["ar"] = "داكن", ["fr"] = "Sombre" },
        ["theme.light"] = new() { ["en"] = "Light", ["ar"] = "فاتح", ["fr"] = "Clair" },

        // Misc
        ["scroll.top"] = new() { ["en"] = "Back to top", ["ar"] = "للأعلى", ["fr"] = "Haut de page" },
        ["loading"] = new() { ["en"] = "Loading...", ["ar"] = "جاري التحميل...", ["fr"] = "Chargement..." },
        ["view.course"] = new() { ["en"] = "View Course", ["ar"] = "عرض الدورة", ["fr"] = "Voir le cours" },
        ["lessons"] = new() { ["en"] = "lessons", ["ar"] = "دروس", ["fr"] = "leçons" },

        // Courses
        ["course.html"] = new() { ["en"] = "HTML Fundamentals", ["ar"] = "أساسيات HTML", ["fr"] = "Bases HTML" },
        ["course.html.desc"] = new() { ["en"] = "Learn the structure of web pages and build solid semantic layouts", ["ar"] = "تعلم بنية صفحات الويب وابنِ تخطيطات دلالية صلبة", ["fr"] = "Apprenez la structure des pages web et construisez des mises en page sémantiques solides" },
        ["course.css"] = new() { ["en"] = "CSS Styling Basics", ["ar"] = "أساسيات تنسيق CSS", ["fr"] = "Bases du style CSS" },
        ["course.css.desc"] = new() { ["en"] = "Style your websites with colors, layouts, and modern design principles", ["ar"] = "صمم مواقعك بالألوان والتخطيطات ومبادئ التصميم الحديثة", ["fr"] = "Stylez vos sites web avec des couleurs, des mises en page et des principes de design modernes" },
        ["course.javascript"] = new() { ["en"] = "JavaScript Essentials", ["ar"] = "أساسيات جافاسكريبت", ["fr"] = "Bases JavaScript" },
        ["course.javascript.desc"] = new() { ["en"] = "Learn programming logic and interactive web development", ["ar"] = "تعلم البرمجة التفاعلية تطوير الويب", ["fr"] = "Apprenez la logique de programmation et le développement web interactif" },

        // Courses - Free Videos
        ["video.intro-programming"] = new() { ["en"] = "Introduction to Programming", ["ar"] = "مقدمة في البرمجة", ["fr"] = "Introduction à la programmation" },
        ["video.intro-web-dev"] = new() { ["en"] = "Introduction to Web Development", ["ar"] = "مقدمة في تطوير الويب", ["fr"] = "Introduction au développement web" },

// Videos & Courses - specific strings
        ["video.download"] = new() { ["en"] = "Download Video", ["ar"] = "تحميل الفيديو", ["fr"] = "Télécharger la vidéo" },
        ["course.progress"] = new() { ["en"] = "Progress", ["ar"] = "التقدم", ["fr"] = "Progrès" },
        ["course.status.started"] = new() { ["en"] = "Started", ["ar"] = "بدأت", ["fr"] = "Commencé" },
        ["course.status.completed"] = new() { ["en"] = "Completed", ["ar"] = "مكتملة", ["fr"] = "Terminé" },
        ["course.status.comingsoon"] = new() { ["en"] = "Coming Soon", ["ar"] = "قريباً", ["fr"] = "Bientôt disponible" },
        ["course.videos"] = new() { ["en"] = "videos", ["ar"] = "مقاطع", ["fr"] = "vidéos" },
        ["course.duration"] = new() { ["en"] = "Duration", ["ar"] = "المدة", ["fr"] = "Durée" },
        ["course.lessons"] = new() { ["en"] = "lessons", ["ar"] = "دروس", ["fr"] = "leçons" },

        // HTML Course video titles
        ["video.html.lesson1"] = new() { ["en"] = "What is HTML?", ["ar"] = "ما هو HTML؟", ["fr"] = "Qu'est-ce que HTML?" },
        ["video.html.lesson2"] = new() { ["en"] = "Create Your First Web Page", ["ar"] = "أنشئ أول صفحة ويب", ["fr"] = "Créez votre première page web" },
        ["video.html.lesson3"] = new() { ["en"] = "Headings & Text Structure", ["ar"] = "العناوين وبنية النص", ["fr"] = "Titres et structure du texte" },
        ["video.html.lesson4"] = new() { ["en"] = "Paragraphs & Line Breaks", ["ar"] = "الفقرات وواصل السطر", ["fr"] = "Paragraphes et sauts de ligne" },
        ["video.html.lesson5"] = new() { ["en"] = "Line Break & Horizontal Rule", ["ar"] = "سطر جديد وخط أفقي", ["fr"] = "Saut de ligne et ligne horizontale" },
        ["video.html.lesson6"] = new() { ["en"] = "Text Formatting", ["ar"] = "تنسيق النص", ["fr"] = "Formatage du texte" },
        ["video.html.lesson7"] = new() { ["en"] = "Adding Images", ["ar"] = "إضافة الصور", ["fr"] = "Ajout d'images" },
        ["video.html.lesson8"] = new() { ["en"] = "Creating Links", ["ar"] = "إنشاء الروابط", ["fr"] = "Création de liens" },
        ["video.html.lesson9"] = new() { ["en"] = "Lists in HTML", ["ar"] = "القوائم في HTML", ["fr"] = "Listes en HTML" },
        ["video.html.lesson10"] = new() { ["en"] = "Tables in HTML", ["ar"] = "الجداول في HTML", ["fr"] = "Tableaux en HTML" },
        ["video.html.lesson11"] = new() { ["en"] = "Merging Cells in Tables", ["ar"] = "دمج الخلايا في الجداول", ["fr"] = "Fusionner les cellules" },
        ["video.html.lesson12"] = new() { ["en"] = "Embedding Videos in HTML", ["ar"] = "إدراج الفيديوهات في HTML", ["fr"] = "Intégrer des vidéos" },
        ["video.html.lesson13"] = new() { ["en"] = "Embedding Audio in HTML", ["ar"] = "إدراج الملفات الصوتية", ["fr"] = "Intégrer de l'audio" },
        ["video.html.lesson14"] = new() { ["en"] = "Introduction to Forms", ["ar"] = "مقدمة إلى النماذج", ["fr"] = "Introduction aux formulaires" },
        ["video.html.lesson15"] = new() { ["en"] = "Popular Input Types", ["ar"] = "أشهر أنواع حقول الإدخال", ["fr"] = "Types d'entrée courants" },
        ["video.html.lesson16"] = new() { ["en"] = "More Input Types", ["ar"] = "أنواع أخرى من حقول الإدخال", ["fr"] = "Autres types d'entrée" },
        ["video.html.lesson17"] = new() { ["en"] = "Selection Fields in HTML", ["ar"] = "حقول الاختيار في HTML", ["fr"] = "Champs de sélection" },
        ["video.html.lesson18"] = new() { ["en"] = "Dropdowns & Text Areas", ["ar"] = "القوائم المنسدلة ومربعات النص", ["fr"] = "Menus déroulants et zones de texte" },
        ["video.html.lesson19"] = new() { ["en"] = "Labels & Buttons", ["ar"] = "التسميات والأزرار", ["fr"] = "Étiquettes et boutons" },
        ["video.html.lesson20"] = new() { ["en"] = "Input Attributes", ["ar"] = "التحكم في حقول الإدخال", ["fr"] = "Attributs d'entrée" },
        ["video.html.lesson21"] = new() { ["en"] = "Input Validation", ["ar"] = "التحقق من بيانات الإدخال", ["fr"] = "Validation des entrées" },
        ["video.html.lesson22"] = new() { ["en"] = "Containers (Div & Span)", ["ar"] = "الحاويات في HTML", ["fr"] = "Conteneurs (Div & Span)" },
        ["video.html.lesson23"] = new() { ["en"] = "Semantic HTML", ["ar"] = "العناصر الدلالية في HTML", ["fr"] = "HTML sémantique" },
        ["video.html.lesson24"] = new() { ["en"] = "Paths in HTML", ["ar"] = "المسارات في HTML", ["fr"] = "Chemins en HTML" },
        ["video.html.lesson25"] = new() { ["en"] = "HTML Entities", ["ar"] = "الرموز الخاصة في HTML", ["fr"] = "Entités HTML" },
    };

    public LanguageService(AppState appState)
    {
        _appState = appState;
    }

    public string Get(string key)
    {
        var lang = _appState.CurrentLanguage;
        if (_translations.TryGetValue(key, out var langDict))
        {
            if (langDict.TryGetValue(lang, out var val))
                return val;
            if (langDict.TryGetValue("en", out var fallback))
                return fallback;
        }
        return key;
    }
}
