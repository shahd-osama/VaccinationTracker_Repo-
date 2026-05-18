/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    './Views/**/*.cshtml',
    './Areas/**/*.cshtml',
    './wwwroot/js/**/*.js',
  ],
  darkMode: 'class',
  theme: {
    extend: {
      colors: {
        baby: {
          blue: '#e0f2fe',
          pink: '#fce7f3',
        },
        lavender: {
          50: '#f3e8ff',
          100: '#e0d4ff',
          200: '#ddd6fe',
          300: '#c4b5fd',
          400: '#a78bfa',
          500: '#8b5cf6',
        },
        navy: {
          950: '#001F3F',
          900: '#0A2540',
          800: '#0f2d4a',
          700: '#163a5c',
        },
        tefly: {
          primary: '#5B9BC4',
          accent: '#c4b5fd',
        },
      },
      fontFamily: {
        sans: ['Inter', 'Poppins', 'system-ui', 'sans-serif'],
        display: ['Poppins', 'Inter', 'sans-serif'],
        arabic: ['Cairo', 'Tahoma', 'sans-serif'],
      },
      borderRadius: {
        '4xl': '2rem',
        '5xl': '2.5rem',
      },
      backdropBlur: {
        xs: '2px',
      },
      boxShadow: {
        glass: '0 8px 32px rgba(196, 181, 253, 0.18), 0 2px 8px rgba(91, 155, 196, 0.12)',
        'glass-lg': '0 16px 48px rgba(196, 181, 253, 0.25), 0 4px 12px rgba(91, 155, 196, 0.15)',
        neumorphic: '8px 8px 16px rgba(174, 198, 207, 0.35), -8px -8px 16px rgba(255, 255, 255, 0.9)',
        'neumorphic-dark': '8px 8px 16px rgba(0, 0, 0, 0.45), -4px -4px 12px rgba(91, 155, 196, 0.08)',
      },
      backgroundImage: {
        'accent-gradient': 'linear-gradient(135deg, #c4b5fd 0%, #e0f2fe 100%)',
        'mesh-light':
          'linear-gradient(135deg, #e0f2fe 0%, #f3e8ff 35%, #fce7f3 70%, #e0f2fe 100%)',
        'mesh-dark':
          'linear-gradient(135deg, #001F3F 0%, #0A2540 40%, #16071a 70%, #071827 100%)',
      },
      animation: {
        'fade-up': 'fadeUp 0.5s ease both',
        'fade-in': 'fadeIn 0.35s ease both',
        'pulse-soft': 'pulseSoft 2.5s ease-in-out infinite',
        'theme-spin': 'themeSpin 0.45s cubic-bezier(0.4, 0, 0.2, 1)',
        float: 'float 6s ease-in-out infinite',
        shimmer: 'shimmer 1.5s infinite',
      },
      keyframes: {
        fadeUp: {
          '0%': { opacity: '0', transform: 'translateY(16px)' },
          '100%': { opacity: '1', transform: 'translateY(0)' },
        },
        fadeIn: {
          '0%': { opacity: '0' },
          '100%': { opacity: '1' },
        },
        pulseSoft: {
          '0%, 100%': { opacity: '1' },
          '50%': { opacity: '0.65' },
        },
        themeSpin: {
          '0%': { transform: 'rotate(-90deg) scale(0.8)', opacity: '0' },
          '100%': { transform: 'rotate(0deg) scale(1)', opacity: '1' },
        },
        float: {
          '0%, 100%': { transform: 'translateY(0)' },
          '50%': { transform: 'translateY(-10px)' },
        },
        shimmer: {
          '0%': { backgroundPosition: '-200% 0' },
          '100%': { backgroundPosition: '200% 0' },
        },
      },
      transitionDuration: {
        300: '300ms',
      },
    },
  },
  plugins: [],
};
