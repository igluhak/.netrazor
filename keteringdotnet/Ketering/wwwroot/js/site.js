// Modern Catering Website JavaScript
document.addEventListener("DOMContentLoaded", function () {
  // Initialize all features
  initializeNavigation();
  initializeScrollAnimations();
  initializeScrollToTop();
  initializeFormEnhancements();
  initializeCardAnimations();
  initializeLoader();
});

// Navigation enhancements
function initializeNavigation() {
  const navLinks = document.querySelectorAll(".navbar-nav .nav-link");
  const currentPath = window.location.pathname;

  // Highlight active navigation link
  navLinks.forEach((link) => {
    if (
      link.getAttribute("href") &&
      currentPath.includes(link.getAttribute("href"))
    ) {
      link.classList.add("active");
    }
  });

  // Smooth navbar background on scroll
  window.addEventListener("scroll", () => {
    const navbar = document.querySelector(".navbar");
    if (window.pageYOffset > 50) {
      navbar.style.background = "rgba(255, 255, 255, 0.98)";
      navbar.style.backdropFilter = "blur(20px)";
    } else {
      navbar.style.background = "rgba(255, 255, 255, 0.95)";
    }
  });
}

// Scroll animations with Intersection Observer
function initializeScrollAnimations() {
  const observerOptions = {
    threshold: 0.1,
    rootMargin: "0px 0px -50px 0px",
  };

  const observer = new IntersectionObserver((entries) => {
    entries.forEach((entry, index) => {
      if (entry.isIntersecting) {
        setTimeout(() => {
          entry.target.classList.add("animate-in");
        }, index * 100);
      }
    });
  }, observerOptions);

  // Observe elements for animation
  const animatedElements = document.querySelectorAll(
    ".feature-card, .menu-card, .card",
  );
  animatedElements.forEach((el) => {
    el.classList.add("fade-in");
    observer.observe(el);
  });
}

// Loader management
function initializeLoader() {
  const loader = document.querySelector(".loader-wrapper");

  // Hide loader when page is fully loaded
  window.addEventListener("load", () => {
    if (loader) {
      setTimeout(() => {
        loader.classList.add("hidden");
        setTimeout(() => {
          if (loader.parentNode) {
            loader.parentNode.removeChild(loader);
          }
        }, 500);
      }, 300);
    }
  });

  // Fallback: hide loader after max 3 seconds
  setTimeout(() => {
    if (loader && !loader.classList.contains("hidden")) {
      loader.classList.add("hidden");
    }
  }, 3000);
}

// Card hover animations
function initializeCardAnimations() {
  const cards = document.querySelectorAll(".card, .feature-card, .menu-card");

  cards.forEach((card) => {
    card.addEventListener("mouseenter", function () {
      const img = this.querySelector("img");
      if (img) {
        img.style.transform = "scale(1.05)";
      }
    });

    card.addEventListener("mouseleave", function () {
      const img = this.querySelector("img");
      if (img) {
        img.style.transform = "scale(1)";
      }
    });
  });
}

// Form enhancements
function initializeFormEnhancements() {
  // Enhanced form inputs
  const formInputs = document.querySelectorAll(".form-control, .form-select");

  formInputs.forEach((input) => {
    // Focus effects
    input.addEventListener("focus", function () {
      this.style.transform = "translateY(-1px)";
      this.style.boxShadow =
        "0 0 0 3px rgba(230, 126, 34, 0.15), 0 4px 12px rgba(0,0,0,0.1)";
    });

    input.addEventListener("blur", function () {
      this.style.transform = "translateY(0)";
      this.style.boxShadow = "";
    });

    // Check initial value
    if (input.value) {
      input.classList.add("has-value");
    }

    input.addEventListener("input", function () {
      if (this.value) {
        this.classList.add("has-value");
      } else {
        this.classList.remove("has-value");
      }
    });
  });

  // Form submission handling
  const forms = document.querySelectorAll("form");
  forms.forEach((form) => {
    form.addEventListener("submit", function () {
      const submitBtn = this.querySelector(
        '[type="submit"], button[type="submit"]',
      );
      if (submitBtn && !submitBtn.disabled) {
        submitBtn.innerHTML =
          '<span class="spinner-border spinner-border-sm me-2"></span>Učitavanje...';
        submitBtn.disabled = true;
      }
    });
  });
}

// Scroll to top button
function initializeScrollToTop() {
  // Create scroll to top button
  let scrollBtn = document.querySelector(".scroll-to-top");
  if (!scrollBtn) {
    scrollBtn = document.createElement("button");
    scrollBtn.className = "scroll-to-top";
    scrollBtn.innerHTML = "↑";
    scrollBtn.setAttribute("aria-label", "Scroll to top");
    document.body.appendChild(scrollBtn);
  }

  // Show/hide button based on scroll position
  window.addEventListener("scroll", () => {
    if (window.pageYOffset > 300) {
      scrollBtn.classList.add("visible");
    } else {
      scrollBtn.classList.remove("visible");
    }
  });

  // Smooth scroll to top
  scrollBtn.addEventListener("click", () => {
    window.scrollTo({ top: 0, behavior: "smooth" });
  });
}

// Smooth scrolling for anchor links
document.querySelectorAll('a[href^="#"]').forEach((anchor) => {
  anchor.addEventListener("click", function (e) {
    e.preventDefault();
    const target = document.querySelector(this.getAttribute("href"));
    if (target) {
      target.scrollIntoView({ behavior: "smooth", block: "start" });
    }
  });
});

// Error handling for images
document.querySelectorAll("img").forEach((img) => {
  img.addEventListener("error", function () {
    this.style.display = "none";
    console.warn("Image failed to load:", this.src);
  });

  // Add loading attribute if not present
  if (!img.hasAttribute("loading")) {
    img.setAttribute("loading", "lazy");
  }
});

// Utility function
function debounce(func, wait) {
  let timeout;
  return function executedFunction(...args) {
    const later = () => {
      clearTimeout(timeout);
      func(...args);
    };
    clearTimeout(timeout);
    timeout = setTimeout(later, wait);
  };
}
