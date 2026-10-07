/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./Views/**/*.cshtml",
    "./wwwroot/**/*.html"
  ],
  theme: {
    extend: {
      colors: {
        primary: "#063B70",
        accent: "#08BFE8",
        surface: "#F5F8FA",
        content: "#111827",
        muted: "#64748B",
        border: "#E2E8F0"
      },
      fontFamily: {
        sans: ['Inter', 'sans-serif'],
      },
      boxShadow: {
        'card': '0 2px 8px rgba(0,0,0,0.06)',
        'card-hover': '0 8px 24px rgba(0,0,0,0.10)',
      }
    }
  },
  plugins: [],
}
