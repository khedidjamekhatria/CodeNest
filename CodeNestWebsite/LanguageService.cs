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
        ["nav.testimonials"] = new() { ["en"] = "Testimonials", ["ar"] = "الآراء", ["fr"] = "Avis" },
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

        ["testimonials.title"] = new() { ["en"] = "Learners' Reviews", ["ar"] = "آراء المتعلمين", ["fr"] = "Avis des Apprenants" },
        ["testimonials.subtitle"] = new() { ["en"] = "What learners say about us", ["ar"] = "ماذا يقول المتعلمون عنا", ["fr"] = "Ce que les apprenants disent de nous" },
        ["testimonials.form_title"] = new() { ["en"] = "Share Your Opinion", ["ar"] = "شاركنا رأيك", ["fr"] = "Partagez votre avis" },
        ["testimonials.text_placeholder"] = new() { ["en"] = "Write your review...", ["ar"] = "اكتب رأيك...", ["fr"] = "Écrivez votre avis..." },
        ["testimonials.submit"] = new() { ["en"] = "Submit", ["ar"] = "إرسال", ["fr"] = "Envoyer" },
        ["testimonials.edit"] = new() { ["en"] = "Edit", ["ar"] = "تعديل", ["fr"] = "Modifier" },
        ["testimonials.delete"] = new() { ["en"] = "Delete", ["ar"] = "حذف", ["fr"] = "Supprimer" },
        ["testimonials.save"] = new() { ["en"] = "Save", ["ar"] = "حفظ", ["fr"] = "Enregistrer" },
        ["testimonials.cancel"] = new() { ["en"] = "Cancel", ["ar"] = "إلغاء", ["fr"] = "Annuler" },
        ["testimonials.delete_confirm"] = new() { ["en"] = "Delete this review?", ["ar"] = "حذف هذا الرأي؟", ["fr"] = "Supprimer cet avis?" },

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
        ["video.ai-web-design"] = new() { ["en"] = "Create a Professional Website with One Command | AI Website Design with Gemini", ["ar"] = "أنشئ واجهة موقع احترافية بأمر واحد فقط | تصميم مواقع بالذكاء الاصطناعي Gemini", ["fr"] = "Créez un site web professionnel en une seule commande | Conception de sites web par IA Gemini" },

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

        // Premium Courses
        ["premium.title"] = new() { ["en"] = "Premium Courses", ["ar"] = "دورات مدفوعة", ["fr"] = "Cours Premium" },
        ["premium.subtitle"] = new() { ["en"] = "Professional courses to level up your skills", ["ar"] = "دورات احترافية لتطوير مهاراتك", ["fr"] = "Cours professionnels pour améliorer vos compétences" },
        ["premium.badge"] = new() { ["en"] = "Premium", ["ar"] = "مميز", ["fr"] = "Premium" },
        ["premium.details"] = new() { ["en"] = "View Details", ["ar"] = "عرض التفاصيل", ["fr"] = "Voir les détails" },
        ["premium.hide"] = new() { ["en"] = "Hide Details", ["ar"] = "إخفاء التفاصيل", ["fr"] = "Masquer les détails" },
        ["premium.topics"] = new() { ["en"] = "Topics", ["ar"] = "المحاور", ["fr"] = "Sujets" },
        ["premium.duration"] = new() { ["en"] = "Duration", ["ar"] = "المدة", ["fr"] = "Durée" },
        ["premium.lessons"] = new() { ["en"] = "lessons", ["ar"] = "دروس", ["fr"] = "leçons" },
        ["premium.contact"] = new() { ["en"] = "Register or Inquire", ["ar"] = "للتسجيل أو الاستفسار", ["fr"] = "Inscription ou renseignement" },
        ["premium.pdf"] = new() { ["en"] = "Download Course PDF", ["ar"] = "تحميل تفاصيل الدورة PDF", ["fr"] = "Télécharger le PDF du cours" },
        ["premium.computer-google"] = new() { ["en"] = "Computer Science & Google Tools", ["ar"] = "الإعلام الآلي وأدوات Google", ["fr"] = "Informatique et outils Google" },
        ["premium.computer-google.desc"] = new() { ["en"] = "A comprehensive course to learn the basics of computer science and use the most important Google tools for study and work.", ["ar"] = "دورة شاملة لتعلم أساسيات الإعلام الآلي واستعمال أهم أدوات Google في الدراسة والعمل.", ["fr"] = "Un cours complet pour apprendre les bases de l'informatique et utiliser les outils Google essentiels." },
        ["premium.web-dev"] = new() { ["en"] = "Web Development", ["ar"] = "إنشاء مواقع الويب", ["fr"] = "Création de sites web" },
        ["premium.web-dev.desc"] = new() { ["en"] = "A professional course to learn modern web development step by step.", ["ar"] = "دورة احترافية لتعلم تطوير مواقع الويب الحديثة خطوة بخطوة.", ["fr"] = "Un cours professionnel pour apprendre le développement web moderne étape par étape." },
        ["premium.hours"] = new() { ["en"] = "hours", ["ar"] = "ساعات", ["fr"] = "heures" },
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

        // CSS Lessons
        ["video.css.lesson1"] = new() { ["en"] = "Introduction to CSS — What is CSS, Why We Need It, How It Works, and Ways to Link It", ["ar"] = "مقدمة إلى CSS — ما هو CSS، ولماذا نحتاجه، وكيف يعمل، وطرق ربطه", ["fr"] = "Introduction au CSS — Qu'est-ce que le CSS, pourquoi en avons-nous besoin, comment ça marche, et les façons de le lier" },
        ["video.css.lesson2"] = new() { ["en"] = "Element Selector in CSS — How to Target HTML Elements", ["ar"] = "Element Selector في CSS — كيفية استهداف عناصر HTML", ["fr"] = "Sélecteur d'élément en CSS — Comment cibler les éléments HTML" },
        ["video.css.lesson3"] = new() { ["en"] = "Class and ID in CSS — The Difference Between Them and When to Use Each", ["ar"] = "Class و ID في CSS — الفرق بينهما ومتى نستخدم كل واحد", ["fr"] = "Classe et ID en CSS — La différence entre eux et quand utiliser chacun" },
        ["video.css.lesson4"] = new() { ["en"] = "Group Selector and Universal Selector in CSS — Style Multiple Elements Easily", ["ar"] = "Group Selector و Universal Selector في CSS — تنسيق عدة عناصر بسهولة", ["fr"] = "Sélecteur de groupe et sélecteur universel en CSS — Styliser plusieurs éléments facilement" },

        // ── Series section ──────────────────────────────────────────────────────────
        ["series.title"] = new() { ["en"] = "Series", ["ar"] = "السلسلات", ["fr"] = "Séries" },
        ["series.posts"] = new() { ["en"] = "posts", ["ar"] = "منشور", ["fr"] = "publications" },
        ["series.download"] = new() { ["en"] = "Download PDF", ["ar"] = "تحميل PDF", ["fr"] = "Télécharger PDF" },
        ["series.watch"] = new() { ["en"] = "Watch", ["ar"] = "مشاهدة", ["fr"] = "Regarder" },
        ["series.prev"] = new() { ["en"] = "Previous", ["ar"] = "السابق", ["fr"] = "Precedent" },
        ["series.next"] = new() { ["en"] = "Next", ["ar"] = "التالي", ["fr"] = "Suivant" },

        ["series.freelancer"] = new() { ["en"] = "Freelancer Series", ["ar"] = "سلسلة فريلانس", ["fr"] = "Série Freelance" },
        ["series.self-learning"] = new() { ["en"] = "Self-Learning Series", ["ar"] = "سلسلة التعلم الذاتي", ["fr"] = "Série d'auto-apprentissage" },

        // Freelancer Series — Post 1
        ["series.freelancer.p1.title"] = new() { ["en"] = "What is Freelancing?", ["ar"] = "وش هو الفريلانس؟", ["fr"] = "Qu'est-ce que le Freelance?" },
        ["series.freelancer.p1.content"] = new() {
            ["en"] = "Starting today, we begin a series on freelancing, sharing insights from my experience. First thing: What is freelancing?\n\nA freelancer is someone who works for themselves, offering a skill to people for a fee. You don't need a university degree or certificate — you just need to be good at what you do.\n\nWhat makes freelancers special is freedom — they can accept or refuse work, choose when to work and with whom. But once they commit, they must deliver.\n\nNote: Common misconception — Freelancing doesn't mean only working online. It means offering a service independently for pay, whether online or offline.\n\nExamples:\n- Designer, programmer, translator, writer (online)\n- Builder, carpenter, electrician, tailor, mechanic (offline)\n\nWhen can you call yourself a freelancer?\n- You have a skill or service to offer\n- You work independently (not as a permanent employee)\n- You get paid per project or task\n- You are free to accept or reject projects\n- You manage your own time, clients, and commitments",
            ["ar"] = "<h4>أول نقطة: ما هو العمل الحر؟</h4>\n\nالعامل الحر هو شخص يعمل لحسابه الخاص، يمتلك مهارة يقدمها للناس مقابل أجر. وليس من الضروري أن تكون هذه المهارة قد درستها في الجامعة أو حصلت على شهادة فيها، المهم أن تكون قادرا على أدائها بإتقان.\n\nأكثر ما يميز العامل الحر هو الحرية، فهو يستطيع قبول الخدمة أو رفضها، ويختار متى يعمل ومع من يعمل. ولكن عندما يوافق على مشروع، يجب عليه الالتزام بالاتفاق من حيث الجودة والوقت.\n\n<b>ملاحظة:</b> هناك مفهوم خاطئ شائع... العمل الحر لا يعني العمل على الإنترنت فقط. العمل الحر هو تقديم خدمة أو مهارة بشكل مستقل مقابل أجر، سواء كانت الخدمة عبر الإنترنت أو على أرض الواقع.\n\n<b>أمثلة:</b>\n<ul>\n<li>مصمم، مبرمج، مترجم، أو كاتب عبر الإنترنت.</li>\n<li>بناء يعمل في المشاريع، نجار، كهربائي، خياط، ميكانيكي، أو أي صاحب حرفة يقدم خدماته بشكل مستقل للزبائن.</li>\n</ul>\n\n<h4>متى يمكنك القول: أنا عامل حر؟</h4>\n<ul>\n<li>لديك مهارة أو خدمة تستطيع تقديمها.</li>\n<li>تعمل بشكل مستقل وليس كموظف دائم.</li>\n<li>تتقاضى أجرك مقابل الخدمة أو المشروع الذي تنجزه.</li>\n<li>لديك حرية قبول أو رفض المشاريع.</li>\n<li>أنت المسؤول عن تنظيم وقتك، والتعامل مع الزبائن، وتنفيذ التزاماتك.</li>\n</ul>",
            ["fr"] = "Aujourd'hui, nous commençons une serie sur le freelancing. Premiere question : Qu'est-ce que le freelance?\n\nUn freelance est une personne qui travaille a son compte, offrant une competence contre remuneration. Pas besoin de diplome universitaire — l'important est de maitriser son metier.\n\nCe qui distingue le freelance, c'est la liberte : accepter ou refuser un projet, choisir ses horaires et ses clients. Mais une fois engage, il doit livrer.\n\nIdee recue : Le freelance ne signifie pas travailler uniquement en ligne. C'est offrir un service de facon independante, que ce soit en ligne ou sur le terrain.\n\nExemples : Designer, developpeur, traducteur, ecrivain (en ligne) — Constructeur, menuisier, electricien, tailleur, mecanicien (terrain).\n\nQuand peut-on se dire freelance ?\n- Vous avez une competence ou service a offrir\n- Vous travaillez en independant\n- Vous etes paye par projet\n- Vous etes libre d'accepter ou refuser\n- Vous gerez votre temps et vos clients"
        },

        // Freelancer Series — Post 2
        ["series.freelancer.p2.title"] = new() { ["en"] = "Pros and Cons of Freelancing", ["ar"] = "إيجابيات وسلبيات الفريلانس", ["fr"] = "Avantages et Inconvénients du Freelance" },
        ["series.freelancer.p2.content"] = new() {
            ["en"] = "After learning what freelancing is, let's talk about the pros and cons of online freelancing.\n\nPros:\n- Work from anywhere with internet\n- Choose your own hours\n- Freedom to pick projects and clients\n- Work with clients worldwide\n- Income isn't fixed — grow with your skills\n- Start with minimal resources: computer, skill, internet\n\nCons:\n- Need stable internet\n- In some countries (like Algeria), online payments can be challenging\n- Finding clients is hard at first — need patience, portfolio, and reputation\n- Income isn't always stable — some months great, others slow\n- You're responsible for everything: finding clients, communication, delivery, problem-solving\n\nFreelancing isn't a get-rich-quick path, but it's not impossible either. If you have a skill, keep learning, and stay patient, you can build an excellent career.",
            ["ar"] = "<h4>الإيجابيات:</h4>\n<ul>\n<li>العمل من أي مكان يتوفر فيه اتصال بالإنترنت.</li>\n<li>اختيار وقت العمل حسب ظروفك.</li>\n<li>حرية اختيار المشاريع والزبائن.</li>\n<li>إمكانية العمل مع زبائن من مختلف دول العالم.</li>\n<li>الدخل غير ثابت، ومع تطوير مهاراتك وخبرتك يمكنك زيادة أرباحك.</li>\n<li>يمكنك البدء بإمكانيات بسيطة: حاسوب، مهارة، واتصال بالإنترنت.</li>\n</ul>\n\n<h4>السلبيات:</h4>\n<ul>\n<li>يجب أن يتوفر لديك اتصال مستقر بالإنترنت، لأنه أساس الخدمة.</li>\n<li>في بعض الدول (ومنها الجزائر) الدفع الإلكتروني واستلام الأموال لا يزال فيه بعض التحديات مقارنة بدول أخرى.</li>\n<li>في البداية، جذب الزبائن يكون صعبا، ويجب عليك الصبر وبناء معرض أعمال وسمعة جيدة.</li>\n<li>الدخل غير ثابت، فقد يكون شهر ممتازا وشهر آخر ضعيفا.</li>\n<li>أنت المسؤول عن كل شيء: البحث عن الزبائن، التواصل، تنفيذ الخدمة، وحل أي مشكلة تواجهك.</li>\n</ul>\n\nالعمل الحر ليس طريقا سهلا للمال، ولكنه ليس مستحيلا أيضا. إذا كنت تمتلك مهارة، وتتعلم باستمرار، وتصبر على البداية، يمكنك بناء مسار مهني ممتاز بإذن الله.",
            ["fr"] = "Apres avoir decouvert ce qu'est le freelance, parlons des avantages et inconvenients.\n\nAvantages:\n- Travailler de n'importe ou\n- Choisir vos horaires\n- Liberte de choix des projets et clients\n- Travailler avec des clients du monde entier\n- Revenu non fixe — evolue avec vos competences\n- Commencer avec un minimum : ordinateur, competence, internet\n\nInconvenients:\n- Internet stable requis\n- Dans certains pays, les paiements en ligne sont difficiles\n- Trouver des clients est difficile au debut\n- Revenu irregulier\n- Vous gerez tout : prospection, communication, livraison"
        },

        // Freelancer Series — Post 3
        ["series.freelancer.p3.title"] = new() { ["en"] = "How to Start Freelancing from Zero?", ["ar"] = "كيفاش نبدأ الفريلانس من الصفر؟", ["fr"] = "Comment Démarrer le Freelance de Zéro?" },
        ["series.freelancer.p3.content"] = new() {
            ["en"] = "The most common question: How do I start freelancing from scratch? Many think the first step is creating an account on freelance platforms... but actually, it starts before that.\n\n1. Learn a skill — Something people need and will pay for: design, web development, content writing, translation, video editing, digital marketing...\n\n2. Practice — Don't just watch tutorials. The more you practice, the better you get.\n\n3. Build a portfolio — Even without clients, create sample projects to showcase your work.\n\n4. Learn client communication — Communication, deadlines, and understanding requirements matter as much as the skill itself.\n\n5. Choose a platform to find your first client — Freelance websites or social media.\n\nFreelancing doesn't start with the first client... It starts the day you decide to learn a skill and commit until you can offer it to others.",
            ["ar"] = "كثير من الناس يظنون أن أول خطوة هي فتح حساب في مواقع العمل الحر... ولكن في الحقيقة، البداية تكون قبل ذلك.\n\n<h4>أولا: تعلم مهارة</h4>\nيجب أن تمتلك مهارة يحتاجها الناس ومستعدون للدفع مقابلها، مثل: التصميم، برمجة المواقع أو التطبيقات، كتابة المحتوى، الترجمة، المونتاج، التسويق الرقمي. وهناك مهارات أخرى كثيرة.\n\n<h4>ثانيا: طبق وتدرب</h4>\nلا تكتف بالمشاهدة والدروس. كلما طبقت أكثر، كلما تحسنت مهارتك.\n\n<h4>ثالثا: أنشئ معرض أعمال (Portfolio)</h4>\nحتى لو لم يكن لديك زبائن، أنجز مشاريع تجريبية لتري الناس مستوى خدمتك.\n\n<h4>رابعا: تعلم كيفية التعامل مع الزبون</h4>\nالتواصل، احترام المواعيد، وفهم طلبات العميل مهمة بقدر أهمية المهارة نفسها.\n\n<h4>خامسا: اختر منصة أو طريقة للعثور على أول زبون</h4>\nيمكنك البدء من مواقع العمل الحر، أو حتى من مواقع التواصل الاجتماعي إذا كنت تعرض أعمالك باستمرار.\n\n<b>وأهم نصيحة...</b> لا تنتظر حتى تكون مستعدا تماما قبل أن تبدأ. ابدأ بالمستوى الذي أنت فيه، وطور نفسك مع كل مشروع.\n\nالعمل الحر لا يبدأ مع أول زبون... العمل الحر يبدأ في اليوم الذي تقرر فيه تعلم مهارة وتلتزم حتى تصل إلى مستوى يمكنك من تقديمها للناس.",
            ["fr"] = "La question la plus frequente : Comment demarrer le freelance de zero?\n\n1. Apprenez une competence — Design, developpement web, redaction, traduction, montage video, marketing digital...\n\n2. Pratiquez — Ne vous limitez pas aux tutoriels. Plus vous pratiquez, plus vous progressez.\n\n3. Creez un portfolio — Meme sans clients, realisez des projets pour montrer votre travail.\n\n4. Apprenez la communication client — Le relationnel compte autant que la competence.\n\n5. Choisissez une plateforme — Sites freelance ou reseaux sociaux.\n\nLe freelance ne commence pas avec le premier client... Il commence quand vous decidez d'apprendre une competence."
        },

        // Freelancer Series — Post 4
        ["series.freelancer.p4.title"] = new() { ["en"] = "How to Choose the Right Skill?", ["ar"] = "كيفاش تختار المهارة المناسبة؟", ["fr"] = "Comment Choisir la Bonne Compétence?" },
        ["series.freelancer.p4.content"] = new() {
            ["en"] = "A common mistake is choosing a skill because it's trending or because you heard it makes money.\n\nThe truth: Choosing a skill should be based on 3 things:\n\n1. You love it — You'll spend hours learning; if you don't enjoy it, you'll quit quickly.\n\n2. People need it — Choose a skill with market demand.\n\n3. You can learn it — Don't underestimate any skill. Every expert was once a beginner.\n\nIn-demand skills:\n- Web & app development\n- Graphic design\n- UI/UX design\n- Video editing & production\n- Content writing\n- Translation\n- Digital marketing\n- Social media management\n- Ad management (Meta Ads)\n- Order confirmation\n- Customer service\n- Voice-over\n- Data entry\n- Virtual assistant\n\nFocus on ONE skill until you're good at it, then add more.",
            ["ar"] = "هناك خطأ يقع فيه كثير من الناس، وهو اختيار المهارة لأنها رائجة أو لأنهم سمعوا أن فيها مالا كثيرا.\n\nولكن الحقيقة هي أن اختيار المهارة يجب أن يكون مبنيا على ثلاثة نقاط:\n\n<h4>أولا: أن تحبها</h4>\nلأنك ستقضي ساعات طويلة في تعلمها، وإذا لم تكن تميل إليها فسوف تمل بسرعة.\n\n<h4>ثانيا: أن الناس يحتاجونها</h4>\nاختر مهارة عليها طلب في السوق، لأن الهدف في النهاية هو تقديم خدمة الناس مستعدة للدفع مقابلها.\n\n<h4>ثالثا: أن تستطيع تعلمها</h4>\nلا تستصغر أي مهارة. فجميع المحترفين كانوا مبتدئين في يوم من الأيام، والمهم هو الاستمرار.\n\n<b>أمثلة على مهارات مطلوبة:</b>\n<ul>\n<li>برمجة المواقع والتطبيقات.</li>\n<li>تصميم الجرافيك.</li>\n<li>تصميم واجهات المستخدم (UI/UX).</li>\n<li>المونتاج وصناعة الفيديو.</li>\n<li>كتابة المحتوى.</li>\n<li>الترجمة.</li>\n<li>التسويق الرقمي.</li>\n<li>إدارة صفحات التواصل الاجتماعي.</li>\n<li>إدارة الإعلانات الممولة (Meta Ads).</li>\n<li>تأكيد الطلبات.</li>\n<li>خدمة العملاء.</li>\n<li>التعليق الصوتي.</li>\n<li>إدخال البيانات.</li>\n<li>المساعدة الافتراضية (Virtual Assistant).</li>\n</ul>\n\n<b>نصيحة:</b> لا تحاول تعلم خمس مهارات في نفس الوقت. ركز على مهارة واحدة حتى تصل فيها إلى مستوى جيد، وبعدها يمكنك إضافة مهارات أخرى تكملها.\n\nوتذكر أن المهارة التي تنجح فيها ليست بالضرورة هي الأكثر ربحا، وإنما هي المهارة التي تستطيع الاستمرار في تعلمها وتطويرها.",
            ["fr"] = "Beaucoup choisissent une competence parce que c'est une tendance. La realite : choisissez sur 3 criteres :\n\n1. Vous l'aimez — Vous y passerez des heures.\n2. Les gens en ont besoin — Une competence demandee sur le marche.\n3. Vous pouvez l'apprendre — Tout expert a debute.\n\nCompetences demandees : Developpement web/applications, Design graphique, UI/UX, Montage video, Redaction, Traduction, Marketing digital, Gestion de reseaux sociaux, Publicites, Service client, Voice-over, Saisie de donnees, Assistant virtuel.\n\nConcentrez-vous sur UNE competence a la fois."
        },

        // Freelancer Series — Post 5
        ["series.freelancer.p5.title"] = new() { ["en"] = "Do You Need a Certificate?", ["ar"] = "هل الشهادات ضرورية؟", ["fr"] = "Les Certificats sont-ils Nécessaires?" },
        ["series.freelancer.p5.content"] = new() {
            ["en"] = "Short answer: No, not required.\n\nIn freelancing, clients care about results more than certificates. If you can deliver quality work on time, you can compete with certified professionals.\n\nBut that doesn't mean certificates have no value. They can build trust, especially in certain fields. But a certificate alone isn't enough without real skill.\n\nClients will ask:\n- What can you do?\n- Show me your past work\n- Do you have experience?\n\nBuild a strong portfolio — it's often more powerful than any certificate.\n\nIf you have both certificate and skill — excellent. If you have skill and proven work — you can still succeed.\n\nBottom line: Certificate is a bonus. Skill, commitment, and quality are the foundation.",
            ["ar"] = "هل يجب أن تكون لديك شهادة لتبدأ العمل الحر؟\n\nالجواب المختصر: <b>لا، ليس شرطا.</b>\n\nفي العمل الحر، معظم الزبائن يهتمون بالنتيجة أكثر من الشهادة. فإذا كنت تتقن عملك وتحترم المواعيد وتقدم خدمة بجودة، فلديك فرصة لمنافسة حتى الأشخاص الحاصلين على شهادات.\n\nلكن هذا لا يعني أن الشهادة ليس لها قيمة. فالشهادة يمكن أن تزيد ثقة الناس بك، خاصة في بعض المجالات، ولكنها وحدها لا تكفي إذا لم يكن لديك تطبيق ومهارة حقيقية.\n\nالزبون غالبا سيسألك:\n<ul>\n<li>ماذا تستطيع أن تفعل؟</li>\n<li>أرني أعمالك السابقة.</li>\n<li>هل لديك تجربة؟</li>\n</ul>\n\nلهذا السبب، ركز على بناء <b>معرض أعمال (Portfolio)</b> قوي، لأنه في كثير من الأحيان يكون أقوى من أي شهادة.\n\nإذا كنت تملك شهادة ومهارة، فهذا ممتاز.\nوإذا لم تكن تملك شهادة ولكنك تملك مهارة وأعمالا تثبت مستواك، يمكنك أيضا النجاح في العمل الحر.\n\n<h4>الخلاصة:</h4>\nالشهادة ميزة إضافية، أما المهارة والالتزام وجودة الخدمة فهم الأساس.",
            ["fr"] = "Faut-il un certificat pour démarrer le freelance? Non, pas obligatoire.\n\nEn freelance, les clients regardent les résultats, pas les diplômes. Si vous livrez un travail de qualité à temps, vous pouvez concurrencer les certifiés.\n\nCela dit, un certificat peut renforcer la confiance. Mais il ne suffit pas sans compétence réelle.\n\nLes clients demandent : Que savez-vous faire? Montrez vos travaux. Avez-vous de l'expérience?\n\nConstruisez un portfolio solide — il vaut souvent mieux qu'un certificat.\n\nConclusion : Le certificat est un bonus. La compétence et l'engagement sont la base."
        },

        // Freelancer Series — Posts 6-10 (placeholders)
        ["series.freelancer.p6.title"] = new() { ["en"] = "Portfolio: Your Key to Getting the First Client", ["ar"] = "معرض الأعمال (Portfolio): مفتاحك للحصول على أول عميل", ["fr"] = "Portfolio : Votre clé pour obtenir le premier client" },
        ["series.freelancer.p6.content"] = new() {
            ["en"] = "Many beginners think that building a portfolio only comes after working with several clients, but this is incorrect.\n\n<h4>What is a Portfolio?</h4>\nA portfolio is a collection of your work and project samples, showcasing your skills and experience, so a client can evaluate your work quality before hiring you.\n\n<h4>Do I need previous clients to build a portfolio?</h4>\nThe answer is: No.\n\nIf you haven't worked with any client yet, you can create sample projects that reflect your skills, such as:\n<ul>\n<li>If you are a designer, design logos, posts, or visual identities.</li>\n<li>If you are a programmer, create sample websites or applications.</li>\n<li>If you are a content writer, write articles or professional posts.</li>\n<li>If you work in video editing, create sample videos.</li>\n<li>If you work in page management or ads, showcase marketing plans or case studies.</li>\n</ul>\n\nIn most cases, the client doesn't care whether the project is real or sample — they care about the quality of the work and your ability to deliver.\n\n<b>Tip:</b> Don't wait for the first client to start building your portfolio. Start now and create projects that showcase your skills. Quality over quantity — five professional works are better than dozens of average ones.",
            ["ar"] = "يعتقد الكثير من المبتدئين أن إنشاء معرض أعمال لا يكون إلا بعد العمل مع عدد من العملاء، لكن هذا اعتقاد غير صحيح.\n\n<h4>ما هو معرض الأعمال؟</h4>\nمعرض الأعمال (Portfolio) هو مجموعة من أعمالك ونماذج مشاريعك، تعرض من خلالها مهاراتك وخبرتك، حتى يتمكن العميل من تقييم مستوى عملك قبل التعاقد معك.\n\n<h4>هل يجب أن أمتلك عملاء سابقين لإنشاء معرض أعمال؟</h4>\nالإجابة: لا.\n\nإذا لم تعمل مع أي عميل بعد، يمكنك إنشاء مشاريع تجريبية تعكس مهاراتك، مثل:\n<ul>\n<li>إذا كنت مصمما، صمم شعارات أو منشورات أو هويات بصرية.</li>\n<li>إذا كنت مبرمجا، أنشئ مواقع أو تطبيقات تجريبية.</li>\n<li>إذا كنت كاتب محتوى، اكتب مقالات أو منشورات احترافية.</li>\n<li>إذا كنت تعمل في المونتاج، أنجز فيديوهات تجريبية.</li>\n<li>إذا كنت تعمل في إدارة الصفحات أو الإعلانات الممولة، اعرض نماذج أو خططا تسويقية أو دراسات حالة توضح أسلوب عملك.</li>\n</ul>\n\nفي معظم الأحيان، لا يهتم العميل إن كان المشروع حقيقيا أو تجريبيا، بل يهتم بجودة العمل وقدرتك على تنفيذ المطلوب.\n\n<b>نصيحة:</b> لا تنتظر أول عميل حتى تبدأ ببناء معرض أعمالك، بل ابدأ من الآن وأنشئ مشاريع تظهر مهاراتك. وتذكر دائما أن الجودة أهم من الكمية، فخمسة أعمال احترافية أفضل من عشرات الأعمال المتوسطة.",
            ["fr"] = "Beaucoup de debutants pensent que creer un portfolio ne vient qu'apres avoir travaille avec plusieurs clients, mais c'est incorrect.\n\n<h4>Qu'est-ce qu'un portfolio?</h4>\nUn portfolio est une collection de vos travaux et echantillons de projets, montrant vos competences et votre experience, permettant au client d'evaluer votre travail avant de vous embaucher.\n\n<h4>Ai-je besoin de clients precedents pour creer un portfolio?</h4>\nLa reponse est : Non.\n\nSi vous n'avez encore travaille avec aucun client, vous pouvez creer des projets echantillons qui refletent vos competences, comme :\n<ul>\n<li>Si vous etes designer, creez des logos, publications ou identites visuelles.</li>\n<li>Si vous etes programmeur, creez des sites ou applications echantillons.</li>\n<li>Si vous etes redacteur, ecrivez des articles ou publications professionnels.</li>\n<li>Si vous travaillez dans le montage video, creez des videos echantillons.</li>\n<li>Si vous gerez des pages ou des publicites, presentez des plans marketing ou etudes de cas.</li>\n</ul>\n\nDans la plupart des cas, le client ne se soucie pas de savoir si le projet est reel ou echantillon — il se soucie de la qualite du travail et de votre capacite a livrer.\n\n<b>Conseil:</b> N'attendez pas le premier client pour commencer a construire votre portfolio. Commencez des maintenant et creez des projets qui montrent vos competences. La qualite prime sur la quantite.",
        },

        ["series.freelancer.p7.title"] = new() { ["en"] = "Don't Let These Two Things Stop You from Entering Freelancing", ["ar"] = "لا تجعل هذين الأمرين يمنعانك من دخول عالم العمل الحر", ["fr"] = "Ne laissez pas ces deux choses vous empecher d'entrer dans le monde du freelancing" },
        ["series.freelancer.p7.content"] = new() {
            ["en"] = "If you are postponing entering freelancing for these two reasons, you are not alone. Most beginners think the same way.\n\n<h4>1. &quot;I don't have enough experience.&quot;</h4>\nIf you wait until you become an expert, you may never start.\n\nExperience doesn't come by waiting - it comes through learning, practicing, and then working with clients. Every project you complete adds new experience, and every mistake you learn from will make you better in the next project.\n\nStart when you are able to deliver a good service, then keep improving yourself with each experience.\n\n<h4>2. &quot;Competition is too strong.&quot;</h4>\nTrue, competition exists, but it exists in every field, not just freelancing.\n\nCompetition is not a reason to give up - it is a motivation to develop yourself and find what makes you stand out.\n\nDeliver high-quality service, respect deadlines, and take care of client communication, and you will gradually build your reputation.\n\nDon't look at the number of competitors. Instead, ask yourself: <b>What can I offer better?</b>\n\nAlways remember: every professional freelancer started from zero one day, and only reached their current level because they decided to start.",
            ["ar"] = "إذا كنت تؤجل دخول مجال العمل الحر بسبب هذين السببين، فأحب أن أقول لك: أنت لست وحدك، فمعظم المبتدئين يفكرون بالطريقة نفسها.\n\n<h4>1. لا أملك الخبرة الكافية.</h4>\nإذا بقيت تنتظر حتى تصبح خبيرا، فقد لا تبدأ أبدا.\n\nالخبرة لا تأتي بالانتظار، بل تأتي بالتعلم، والتطبيق، ثم العمل مع العملاء. كل مشروع تنجزه سيضيف لك خبرة جديدة، وكل خطأ تتعلم منه سيجعلك أفضل في المشروع الذي يليه.\n\nابدأ عندما تصبح قادرا على تقديم خدمة جيدة، ثم استمر في تطوير نفسك مع كل تجربة.\n\n<h4>2. المنافسة كبيرة.</h4>\nصحيح، المنافسة موجودة، لكنها موجودة في كل المجالات، وليس في العمل الحر فقط.\n\nالمنافسة ليست سببا للاستسلام، بل دافعا لتطوير نفسك والبحث عن طريقة تميزك عن غيرك.\n\nقدم خدمة بجودة عالية، احترم مواعيدك، واهتم بالتعامل الجيد مع العملاء، وستبني سمعتك تدريجيا.\n\nلا تنظر إلى عدد المنافسين، بل اسأل نفسك: <b>ما الذي يمكنني أن أقدمه بشكل أفضل؟</b>\n\nتذكر دائما أن كل محترف في العمل الحر بدأ يوما ما من الصفر، ولم يصل إلى مستواه الحالي إلا لأنه قرر أن يبدأ.",
            ["fr"] = "Si vous reportez votre entree dans le monde du freelancing pour ces deux raisons, je veux vous dire : vous n'etes pas seul. La plupart des debutants pensent de la meme maniere.\n\n<h4>1. Je n'ai pas assez d'experience.</h4>\nSi vous attendez de devenir expert, vous ne commencerez peut-etre jamais.\n\nL'experience ne vient pas en attendant - elle vient par l'apprentissage, la pratique, puis le travail avec les clients. Chaque projet que vous realisez ajoute de l'experience, et chaque erreur vous rendra meilleur pour le projet suivant.\n\nCommencez lorsque vous etes capable de fournir un bon service, puis continuez a vous ameliorer avec chaque experience.\n\n<h4>2. La concurrence est trop forte.</h4>\nVrai, la concurrence existe, mais elle existe dans tous les domaines, pas seulement le freelancing.\n\nLa concurrence n'est pas une raison pour abandonner - c'est une motivation pour vous developper et trouver ce qui vous distingue.\n\nOffrez un service de haute qualite, respectez vos delais, et soignez la communication avec les clients, et vous batirez progressivement votre reputation.\n\nNe regardez pas le nombre de concurrents. Demandez-vous plutot : <b>Que puis-je offrir de mieux ?</b>\n\nSouvenez-vous toujours : tout freelance professionnel a commence de zero un jour, et n'a atteint son niveau actuel que parce qu'il a decide de commencer.",
        },

        ["series.freelancer.p8.title"] = new() { ["en"] = "Top 5 Mistakes Beginners Make in Freelancing", ["ar"] = "أكثر 5 أخطاء يقع فيها المبتدئون في العمل الحر", ["fr"] = "Les 5 erreurs les plus courantes des debutants en freelance" },
        ["series.freelancer.p8.content"] = new() {
            ["en"] = "If you are at the beginning of your freelancing journey, try to avoid these mistakes as they delay your progress more than you expect.\n\n<h4>1. Waiting for perfection before starting</h4>\nSome people spend months or years learning, but never start because they wait until they become experts.\n\n<h4>2. Learning multiple skills at once</h4>\nToday they learn design, tomorrow programming, then video editing... and in the end, they master none.\n\nFocus on one skill until you become good at it, then move to another.\n\n<h4>3. Giving up due to not getting the first client quickly</h4>\nIt is normal for the beginning to take some time. Don't expect to land your first client after a day or a week.\n\nPersistence is what makes the difference.\n\n<h4>4. Neglecting skill development</h4>\nGetting the first client is not the end, it is the beginning. The more you develop your skill, the better projects you will get.\n\n<h4>5. Focusing only on money</h4>\nIf your only goal is quick profit, you may get discouraged quickly.\n\nBut if you focus on learning, delivering good service, and building a strong reputation, the results will come in time.\n\n<b>Conclusion:</b> Every successful freelancer made mistakes at the beginning, but the difference is that they learned from them and did not stop.",
            ["ar"] = "إذا كنت في بداية رحلتك في العمل الحر، حاول أن تتجنب هذه الأخطاء، لأنها تؤخر تقدمك أكثر مما تتوقع.\n\n<h4>1. انتظار الكمال قبل البداية</h4>\nبعض الأشخاص يقضون أشهرا أو سنوات في التعلم، لكن لا يبدؤون أبدا لأنهم ينتظرون أن يصبحوا محترفين.\n\n<h4>2. تعلم عدة مهارات في وقت واحد</h4>\nاليوم يتعلم التصميم، وغدا البرمجة، وبعدها المونتاج... وفي النهاية لا يتقن أي مهارة.\n\nركز على مهارة واحدة حتى تصبح جيدا فيها، ثم انتقل إلى غيرها.\n\n<h4>3. الاستسلام بسبب عدم الحصول على أول عميل بسرعة</h4>\nمن الطبيعي أن تأخذ البداية بعض الوقت. لا تتوقع أن تحصل على أول عميل بعد يوم أو أسبوع.\n\nالاستمرار هو ما يصنع الفرق.\n\n<h4>4. إهمال تطوير المهارة</h4>\nالحصول على أول عميل ليس النهاية، بل البداية. كلما طورت مهارتك، زادت فرصك في الحصول على مشاريع أفضل.\n\n<h4>5. التركيز على المال فقط</h4>\nإذا كان هدفك الوحيد هو الربح السريع، فقد تشعر بالإحباط بسرعة.\n\nأما إذا ركزت على التعلم، وتقديم خدمة جيدة، وبناء سمعة قوية، فالنتائج ستأتي مع الوقت.\n\n<b>الخلاصة:</b> كل محترف في العمل الحر ارتكب أخطاء في البداية، لكن الفرق أنه تعلم منها ولم يتوقف.",
            ["fr"] = "Si vous debutez dans le freelancing, essayez d'eviter ces erreurs car elles retardent votre progression plus que vous ne le pensez.\n\n<h4>1. Attendre la perfection avant de commencer</h4>\nCertaines personnes passent des mois ou des annees a apprendre, mais ne commencent jamais car elles attendent de devenir expertes.\n\n<h4>2. Apprendre plusieurs competences a la fois</h4>\nAujourd'hui le design, demain la programmation, puis le montage video... pour au final ne maitriser aucune competence.\n\nConcentrez-vous sur une competence jusqu'a ce que vous soyez bon, puis passez a une autre.\n\n<h4>3. Abandonner faute d'avoir un premier client rapidement</h4>\nIl est normal que le debut prenne du temps. Ne vous attendez pas a decrocher votre premier client apres un jour ou une semaine.\n\nLa persistance fait la difference.\n\n<h4>4. Negliger le developpement de ses competences</h4>\nObtenir le premier client n'est pas la fin, c'est le debut. Plus vous developpez votre competence, meilleurs seront les projets que vous obtiendrez.\n\n<h4>5. Se concentrer uniquement sur l'argent</h4>\nSi votre seul objectif est le profit rapide, vous risquez d'etre decu rapidement.\n\nMais si vous vous concentrez sur l'apprentissage, la qualite du service et la construction d'une reputation solide, les resultats viendront avec le temps.\n\n<b>Conclusion:</b> Tout freelance reussi a commis des erreurs au debut, mais la difference est qu'il en a appris et n'a pas abandonne.",
        },

        ["series.freelancer.p9.title"] = new() { ["en"] = "Essential Skills Every Freelancer Needs", ["ar"] = "مهارات أساسية لا غنى عنها لكل فريلانسر", ["fr"] = "Competences essentielles pour tout freelance" },
        ["series.freelancer.p9.content"] = new() {
            ["en"] = "Many think success in freelancing depends only on mastering a skill like programming or design, but the truth is there are other equally important skills that help you sustain and succeed.\n\n<h4>1. Self-marketing skill</h4>\nYou may be a professional, but if people don't know about your services, you won't get clients.\n\nLearn how to showcase your work, build a name and reputation, and reach the right people.\n\n<h4>2. Self-learning skill</h4>\nThe freelancing field is constantly changing, so never stop learning.\n\nThe more you develop your skills and learn new tools, the better projects you will get.\n\n<h4>3. Client communication skill</h4>\nHow you speak with a client matters as much as the quality of your work.\n\nListen to their needs, be clear, and respond professionally and respectfully.\n\n<h4>4. Time management skill</h4>\nYou are responsible for organizing your day and completing projects on time.\n\nMeeting deadlines is one of the most important reasons clients come back.\n\n<h4>5. Negotiation skill</h4>\nNot every client will accept the first price or offer you propose.\n\nLearn how to discuss pricing and scope professionally while maintaining the value of your service.\n\n<h4>6. Problem-solving skill</h4>\nYou may face unexpected requests, revisions, or challenges during project execution.\n\nA successful freelancer doesn't just deliver what's asked - they find solutions that help the client.\n\n<b>Conclusion:</b> Technical skills get you started, but these skills help you build your name, retain clients, and sustain your freelancing career.",
            ["ar"] = "يعتقد الكثير أن النجاح في العمل الحر يعتمد فقط على إتقان مهارة مثل البرمجة أو التصميم، لكن الحقيقة أن هناك مهارات أخرى لا تقل أهمية، وهي التي تساعدك على الاستمرار والنجاح.\n\n<h4>1. مهارة التسويق لنفسك</h4>\nقد تكون محترفا، لكن إذا لم يعرف الناس خدماتك فلن تحصل على عملاء.\n\nتعلم كيف تعرض أعمالك، وكيف تبني اسما وسمعة جيدة، وكيف توصل خدماتك إلى الأشخاص المناسبين.\n\n<h4>2. مهارة التعلم الذاتي</h4>\nمجال العمل الحر يتغير باستمرار، لذلك لا تتوقف عن التعلم.\n\nكلما طورت مهاراتك وتعلمت أدوات جديدة، زادت فرصك في الحصول على مشاريع أفضل.\n\n<h4>3. مهارة التواصل مع العملاء</h4>\nطريقة حديثك مع العميل لا تقل أهمية عن جودة عملك.\n\nاستمع جيدا لاحتياجاته، كن واضحا في كلامك، واحرص على الرد باحترافية واحترام.\n\n<h4>4. مهارة إدارة الوقت</h4>\nأنت المسؤول عن تنظيم يومك وإنجاز مشاريعك في الوقت المتفق عليه.\n\nاحترام المواعيد من أكثر الأمور التي تجعل العميل يعود إليك مرة أخرى.\n\n<h4>5. مهارة التفاوض</h4>\nليس كل عميل سيقبل أول سعر أو أول عرض تقدمه.\n\nتعلم كيف تناقش السعر ونطاق العمل بطريقة احترافية، مع الحفاظ على قيمة خدمتك.\n\n<h4>6. مهارة حل المشكلات</h4>\nقد تواجه طلبات غير متوقعة أو تعديلات أو تحديات أثناء تنفيذ المشروع.\n\nالعامل الحر الناجح لا يكتفي بتنفيذ المطلوب، بل يبحث عن حلول تساعد العميل.\n\n<b>الخلاصة:</b> المهارة التقنية تجعلك تبدأ، أما هذه المهارات فهي التي تساعدك على بناء اسمك، والحفاظ على عملائك، والاستمرار في مجال العمل الحر.",
            ["fr"] = "Beaucoup pensent que la reussite en freelance repose uniquement sur la maitrise d'une competence comme la programmation ou le design, mais il existe d'autres competences tout aussi importantes.\n\n<h4>1. Savoir se vendre</h4>\nVous pouvez etre professionnel, mais si les gens ne connaissent pas vos services, vous n'aurez pas de clients.\n\nApprenez a presenter vos travaux, batir une reputation et atteindre les bonnes personnes.\n\n<h4>2. Apprentissage autonome</h4>\nLe domaine du freelance evolue constamment, n'arret jamais d'apprendre.\n\nPlus vous developpez vos competences, meilleurs seront vos projets.\n\n<h4>3. Communication client</h4>\nVotre facon de parler au client compte autant que la qualite de votre travail.\n\nEcoutez ses besoins, soyez clair et repondez avec professionnalisme et respect.\n\n<h4>4. Gestion du temps</h4>\nVous etes responsable de l'organisation de votre journee et du respect des delais.\n\nLe respect des echeances est essentiel pour fideliser les clients.\n\n<h4>5. Negociation</h4>\nTous les clients n'accepteront pas votre premier prix ou offre.\n\nApprenez a discuter du tarif et du perimetre du projet professionnellement.\n\n<h4>6. Resolution de problemes</h4>\nVous ferez face a des demandes inattendues ou des defis lors des projets.\n\nUn freelance reussi ne se contente pas d'executer, il trouve des solutions.\n\n<b>Conclusion:</b> Les competences techniques vous font demarrer, mais ces competences vous aident a batir votre reputation, fideliser vos clients et durer.",
        },

        ["series.self-learning.p1.title"] = new() { ["en"] = "Coming Soon", ["ar"] = "قريباً", ["fr"] = "Prochainement" },
        ["series.self-learning.p1.content"] = new() { ["en"] = "This series is being prepared. Stay tuned!", ["ar"] = "هذه السلسلة قيد الإعداد. ترقبونا!", ["fr"] = "Cette série est en préparation. Restez à l'écoute!" },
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
