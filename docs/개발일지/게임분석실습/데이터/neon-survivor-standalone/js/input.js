window.Game = window.Game || {};

(function (Game) {
  Game.keys = {};
  Game.mouse = {
    x: window.innerWidth / 2,
    y: window.innerHeight / 2,
    down: false
  };

  Game.initInput = function ({ onToggleShop, onTogglePause, onToggleDebug, isGameOver, isShopOpen }) {
    window.addEventListener('keydown', (e) => {
      Game.keys[e.code] = true;
      if (e.code === 'KeyB' && !isGameOver()) {
        onToggleShop();
      } else if (e.code === 'Escape') {
        if (isShopOpen()) {
          onToggleShop(false);
        } else if (!isGameOver()) {
          onTogglePause();
        }
      } else if (e.code === 'F2') {
        onToggleDebug();
      }
    });

    window.addEventListener('keyup', (e) => {
      Game.keys[e.code] = false;
    });

    window.addEventListener('mousemove', (e) => {
      Game.mouse.x = e.clientX;
      Game.mouse.y = e.clientY;
    });

    window.addEventListener('mousedown', (e) => {
      if (e.button === 0) Game.mouse.down = true;
    });

    window.addEventListener('mouseup', (e) => {
      if (e.button === 0) Game.mouse.down = false;
    });
  };
})(window.Game);
