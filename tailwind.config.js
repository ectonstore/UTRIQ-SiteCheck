/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ['./src/UTRIQ.SiteCheck.Web/Views/**/*.cshtml', './src/UTRIQ.SiteCheck.Web/wwwroot/js/**/*.js'],
  theme: { extend: { colors: { brand: '#245be9', ink: '#12203d' } } },
  plugins: [],
  corePlugins: { preflight: false }
};
