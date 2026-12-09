window.Game = window.Game || {};

window.Game.state = {
  paused: false,
  shopOpen: false,
  gameOver: false,
  debugCollision: false,
  stage: 1,
  stageKills: 0,
  stageTargetKills: 15,
  totalKills: 0,
  gold: 50,
  shakeTime: 0,
  shakeIntensity: 0,
  spawnTimer: 0,
  bannerTimer: 120,
  bannerText: 'STAGE 1 START'
};

window.Game.player = {
  x: window.innerWidth / 2,
  y: window.innerHeight / 2,
  radius: 16,
  speed: 4.2,
  hp: 100,
  maxHp: 100,
  fireRate: 22,
  fireCooldown: 0,
  damage: 20,
  bulletSpeed: 10,
  multishot: 1,
  magnetRange: 110
};

window.Game.entities = {
  bullets: [],
  enemies: [],
  gems: [],
  particles: [],
  floatingTexts: []
};

window.Game.resetEntities = function () {
  window.Game.entities.bullets = [];
  window.Game.entities.enemies = [];
  window.Game.entities.gems = [];
  window.Game.entities.particles = [];
  window.Game.entities.floatingTexts = [];
};
