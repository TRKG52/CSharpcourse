window.Game = window.Game || {};

(function (Game) {
  const player = Game.player;

  Game.upgrades = [
    {
      id: 'damage',
      name: '플라즈마 코어 강화',
      desc: '탄환 공격력이 +10 증가합니다.',
      level: 1,
      maxLevel: 15,
      baseCost: 40,
      costStep: 30,
      apply: () => { player.damage += 10; }
    },
    {
      id: 'firerate',
      name: '연사 냉각 모듈',
      desc: '공격 속도가 15% 빨라집니다.',
      level: 1,
      maxLevel: 10,
      baseCost: 50,
      costStep: 40,
      apply: () => { player.fireRate = Math.max(5, Math.floor(player.fireRate * 0.85)); }
    },
    {
      id: 'multishot',
      name: '멀티 배럴 확장',
      desc: '동시에 발사하는 탄환 수가 +1 증가합니다.',
      level: 1,
      maxLevel: 5,
      baseCost: 120,
      costStep: 110,
      apply: () => { player.multishot += 1; }
    },
    {
      id: 'speed',
      name: '서보 부스터',
      desc: '이동 속도가 +0.6 증가합니다.',
      level: 1,
      maxLevel: 8,
      baseCost: 35,
      costStep: 25,
      apply: () => { player.speed += 0.6; }
    },
    {
      id: 'maxhp',
      name: '나노 장갑 플레이트',
      desc: '최대 체력 +30 증가 및 체력 30 회복.',
      level: 1,
      maxLevel: 12,
      baseCost: 45,
      costStep: 30,
      apply: () => {
        player.maxHp += 30;
        player.hp = Math.min(player.maxHp, player.hp + 30);
      }
    },
    // [추가] 자석 기능 업그레이드
    {
      id: 'magnet',
      name: '중력 자석 코일',
      desc: '젬 획득 자석 반경이 +45 증가합니다.',
      level: 1,
      maxLevel: 8,
      baseCost: 40,
      costStep: 35,
      apply: () => {
        player.magnetRange = (player.magnetRange || 80) + 45;
      }
    },
    // [추가] 범위 공격 기능 업그레이드
    {
      id: 'splash',
      name: '플라즈마 확산탄',
      desc: '탄환 명중 시 폭발 범위 +25 (주변에 50% 피해).',
      level: 1,
      maxLevel: 8,
      baseCost: 70,
      costStep: 55,
      apply: () => {
        player.explosionRadius = (player.explosionRadius || 0) + 25;
      }
    },
    {
      id: 'repair',
      name: '긴급 수리 키트',
      desc: '체력을 50% 즉시 회복합니다.',
      level: 0,
      maxLevel: 999,
      baseCost: 30,
      costStep: 10,
      isConsumable: true,
      apply: () => {
        player.hp = Math.min(player.maxHp, player.hp + Math.ceil(player.maxHp * 0.5));
      }
    }
  ];

  Game.getUpgradeCost = function (item) {
    const lv = item.isConsumable ? item.level : item.level - 1;
    return item.baseCost + lv * item.costStep;
  };

  Game.resetUpgrades = function () {
    Game.upgrades.forEach((u) => {
      u.level = u.isConsumable ? 0 : 1;
    });
  };
})(window.Game);
