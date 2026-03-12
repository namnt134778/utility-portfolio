type PortfolioSlugPageProps = {
  params: Promise<{
    slug: string;
  }>;
};

const mockData = {
  name: "Vhaoo_",
  role: "Software engineer",
  headline:
    "Software engineer focused on scalable systems, cloud-native infrastructure, and clean architecture.",
  skillsPrimary: ["Java", "Spring Boot", "React Js", "Next Js", "Docker", "CI/CD"],
  skillsSecondary: [
    ".NET",
    "C#",
    "Node JS",
    "Nest JS",
    "Flutter",
    "MySQL",
    "Oracle",
    "MongoDB",
    "Git",
    "Selenium",
    "Odoo",
    "Figma",
  ],
};

export default async function PortfolioSlugPage({
  params,
}: PortfolioSlugPageProps) {
  const { slug: displaySlug } = await params;

  return (
    <div className="min-h-screen bg-zinc-950 text-zinc-50">
      <div className="mx-auto flex min-h-screen max-w-6xl gap-10 px-4 py-10 sm:px-6 lg:px-10">
        {/* Left navigation / profile column */}
        <aside className="sticky top-10 hidden h-[calc(100vh-5rem)] w-64 flex-shrink-0 flex-col justify-between border-r border-zinc-800 pr-6 text-sm text-zinc-300 md:flex">
          <div className="space-y-6">
            <div>
              <div className="text-xs uppercase tracking-[0.2em] text-zinc-500">
                $ {displaySlug}
              </div>
              <h1 className="mt-2 text-2xl font-semibold text-zinc-50">
                {mockData.name}
              </h1>
              <p className="mt-1 text-sm text-emerald-400">{mockData.role}</p>
            </div>

            <nav className="space-y-1">
              {[
                { id: "about", label: "About" },
                { id: "education", label: "Education" },
                { id: "experiences", label: "Experiences" },
                { id: "awards", label: "Awards and Achievements" },
                { id: "projects", label: "Projects" },
                { id: "contact", label: "Contact" },
              ].map((item) => (
                <a
                  key={item.id}
                  href={`#${item.id}`}
                  className="flex items-center justify-between rounded-md px-2 py-1 text-xs text-zinc-400 transition hover:bg-zinc-900 hover:text-zinc-50"
                >
                  <span>{item.label}</span>
                  <span className="text-[10px] text-zinc-500">▍</span>
                </a>
              ))}
            </nav>
          </div>

          <div className="space-y-2 text-xs text-zinc-500">
            <div>$ location --current</div>
            <div className="text-zinc-300">District 3, Ho Chi Minh City</div>
            <div className="mt-3">$ contact --email</div>
            <div className="text-zinc-300">Vhaooforjob@gmail.com</div>
          </div>
        </aside>

        {/* Main content column */}
        <main className="flex-1 space-y-12 text-sm text-zinc-200">
          {/* Header for mobile */}
          <section className="mb-4 border-b border-zinc-800 pb-6 md:hidden">
            <div className="text-xs uppercase tracking-[0.2em] text-zinc-500">
              $ {displaySlug}
            </div>
            <h1 className="mt-2 text-2xl font-semibold text-zinc-50">
              {mockData.name}
            </h1>
            <p className="mt-1 text-sm text-emerald-400">{mockData.role}</p>
          </section>

          {/* About / Skills */}
          <section id="about" className="space-y-4">
            <div className="text-xs font-semibold uppercase tracking-[0.2em] text-zinc-500">
              $ about_me_
            </div>
            <p className="max-w-2xl text-sm leading-relaxed text-zinc-200">
              {mockData.headline}
            </p>

            <div className="mt-4 space-y-3">
              <div className="text-xs font-semibold uppercase tracking-[0.2em] text-zinc-500">
                $ skills_
              </div>
              <div className="flex flex-wrap gap-2 text-xs">
                {mockData.skillsPrimary.map((skill) => (
                  <span
                    key={skill}
                    className="rounded-full border border-emerald-500/40 bg-emerald-500/10 px-3 py-1 font-medium text-emerald-300"
                  >
                    {skill}
                  </span>
                ))}
              </div>
              <div className="flex flex-wrap gap-2 text-xs text-zinc-300">
                {mockData.skillsSecondary.map((skill) => (
                  <span
                    key={skill}
                    className="rounded-full border border-zinc-700 px-3 py-1"
                  >
                    {skill}
                  </span>
                ))}
              </div>
            </div>
          </section>

          {/* Education */}
          <section id="education" className="space-y-4">
            <div className="text-xs font-semibold uppercase tracking-[0.2em] text-zinc-500">
              &gt; Education
            </div>
            <div className="rounded-xl border border-zinc-800 bg-zinc-900/40 p-4">
              <div className="text-xs text-zinc-400">
                Ho Chi Minh University of Foreign Languages and Information
                Technology (HUFLIT)
              </div>
              <div className="mt-1 text-sm font-medium text-zinc-50">
                Bachelor of Information Technology
              </div>
              <div className="mt-1 text-xs text-zinc-500">2021 – 2025</div>
              <div className="mt-2 text-xs text-zinc-400">
                GPA: <span className="font-medium text-zinc-100">3.32/4.0</span>
              </div>
              <ul className="mt-3 list-disc space-y-1 pl-4 text-xs text-zinc-300">
                <li>Outstanding Student of the 2024 Academic Year.</li>
                <li>Student of 5 Merit Award 2024.</li>
                <li>Many academic and extracurricular awards during 2023–2024.</li>
              </ul>
            </div>
          </section>

          {/* Experiences */}
          <section id="experiences" className="space-y-4">
            <div className="text-xs font-semibold uppercase tracking-[0.2em] text-zinc-500">
              &gt; Experiences
            </div>

            <div className="space-y-4">
              <div className="rounded-xl border border-zinc-800 bg-zinc-900/40 p-4">
                <div className="text-xs text-zinc-400">
                  CCHouse Real Estate Company • Freelance
                </div>
                <div className="mt-1 text-sm font-medium text-zinc-50">
                  Full Stack Developer
                </div>
                <div className="mt-1 text-xs text-zinc-500">
                  January 2026 – Present
                </div>
                <ul className="mt-2 list-disc space-y-1 pl-4 text-xs text-zinc-300">
                  <li>
                    Built AI-powered data entry assistant to automate data input and
                    reduce manual errors.
                  </li>
                  <li>Optimized user interfaces to improve usability.</li>
                  <li>Performed database migrations ensuring data integrity.</li>
                </ul>
              </div>

              <div className="rounded-xl border border-zinc-800 bg-zinc-900/40 p-4">
                <div className="text-xs text-zinc-400">
                  FPT IS - FPT Corporation • Fulltime
                </div>
                <div className="mt-1 text-sm font-medium text-zinc-50">
                  Backend Developer
                </div>
                <div className="mt-1 text-xs text-zinc-500">
                  September 2024 – October 2025
                </div>
                <ul className="mt-2 list-disc space-y-1 pl-4 text-xs text-zinc-300">
                  <li>Developed and maintained backend APIs using Spring Boot.</li>
                  <li>
                    Integrated real-time data from sensors and cameras via Kafka.
                  </li>
                  <li>
                    Optimized database schemas with partitioning, indexing and Redis.
                  </li>
                </ul>
              </div>
            </div>
          </section>

          {/* Awards & Achievements */}
          <section id="awards" className="space-y-4">
            <div className="text-xs font-semibold uppercase tracking-[0.2em] text-zinc-500">
              &gt; Awards and Achievements
            </div>
            <div className="rounded-xl border border-zinc-800 bg-zinc-900/40 p-4 text-xs text-zinc-300">
              <div className="text-sm font-medium text-zinc-50">
                Graduation from HUFLIT with distinction
              </div>
              <div className="mt-1 text-zinc-500">March 2025 • HUFLIT</div>
              <p className="mt-2 leading-relaxed">
                After years of late-night coding, group projects and countless cups
                of coffee, I graduated with distinction in Information Technology.
                This milestone reflects the dedication poured into every assignment,
                exam and opportunity to grow, and it marks the starting point for
                the next journey in the tech industry.
              </p>
            </div>
          </section>

          {/* Projects */}
          <section id="projects" className="space-y-4">
            <div className="text-xs font-semibold uppercase tracking-[0.2em] text-zinc-500">
              &gt; Projects
            </div>
            <div className="space-y-4">
              <div className="rounded-xl border border-zinc-800 bg-zinc-900/40 p-4">
                <div className="flex items-center justify-between gap-4">
                  <div>
                    <div className="text-sm font-medium text-zinc-50">
                      Elearning application
                    </div>
                    <div className="mt-1 text-xs text-zinc-500">2024</div>
                  </div>
                  <div className="flex flex-wrap justify-end gap-1 text-[11px] text-zinc-300">
                    <span className="rounded-full border border-zinc-700 px-2 py-0.5">
                      Flutter
                    </span>
                    <span className="rounded-full border border-zinc-700 px-2 py-0.5">
                      NodeJS
                    </span>
                    <span className="rounded-full border border-zinc-700 px-2 py-0.5">
                      MongoDB
                    </span>
                    <span className="rounded-full border border-zinc-700 px-2 py-0.5">
                      AWS
                    </span>
                  </div>
                </div>
                <p className="mt-2 text-xs text-zinc-300">
                  Led development of a feature-rich elearning app with account
                  management, search, favorites, notifications, video playback and
                  episode comments.
                </p>
              </div>

              <div className="rounded-xl border border-zinc-800 bg-zinc-900/40 p-4">
                <div className="flex items-center justify-between gap-4">
                  <div>
                    <div className="text-sm font-medium text-zinc-50">
                      Movie application &amp; Website
                    </div>
                    <div className="mt-1 text-xs text-zinc-500">2025</div>
                  </div>
                  <div className="flex flex-wrap justify-end gap-1 text-[11px] text-zinc-300">
                    <span className="rounded-full border border-zinc-700 px-2 py-0.5">
                      ReactJS
                    </span>
                    <span className="rounded-full border border-zinc-700 px-2 py-0.5">
                      Express
                    </span>
                    <span className="rounded-full border border-zinc-700 px-2 py-0.5">
                      MongoDB
                    </span>
                  </div>
                </div>
                <p className="mt-2 text-xs text-zinc-300">
                  Fully responsive movie streaming website with authentication,
                  search, favorites, watch history and episode viewing.
                </p>
              </div>
            </div>
          </section>

          {/* Contact */}
          <section id="contact" className="space-y-3 border-t border-zinc-800 pt-6">
            <div className="text-xs font-semibold uppercase tracking-[0.2em] text-zinc-500">
              $ contact --info
            </div>
            <div className="space-y-1 text-xs text-zinc-300">
              <div>$ location --current</div>
              <div className="pl-4 text-zinc-200">
                District 3, Ho Chi Minh City
              </div>
              <div className="mt-2">$ contact --email</div>
              <div className="pl-4 text-zinc-200">Vhaooforjob@gmail.com</div>
              <div className="mt-2">$ ls ./social-links</div>
              <div className="pl-4 text-zinc-200">
                GitHub@Vhaooforjob • 0949 847 277
              </div>
            </div>
          </section>
        </main>
      </div>
    </div>
  );
}

