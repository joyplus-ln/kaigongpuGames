import { attemptSwap, createBoard, exampleMoves } from './board.mjs';

const grid = document.querySelector('#board');
const feedback = document.querySelector('#feedback');
const feedbackTitle = document.querySelector('#feedback-title');
const feedbackDetail = document.querySelector('#feedback-detail');
const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
const colors = ['空格', '绿圆', '金菱形', '蓝方块', '珊瑚六边形', '紫三角'];
const tiles = [];
let board = createBoard();
let selected = null;
let hints = [];
let timer = null;

const sameCell = (a, b) => a && b && a.row === b.row && a.column === b.column;

for (const [row, cells] of board.entries()) {
  for (const column of cells.keys()) {
    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'tile';
    button.dataset.cell = `${row + 1},${column + 1}`;
    const gem = document.createElement('span');
    gem.className = 'gem';
    gem.setAttribute('aria-hidden', 'true');
    button.append(gem);
    const cell = { row, column };
    button.addEventListener('click', () => pick(cell));
    button.addEventListener('keydown', event => moveFocus(event, cell));
    grid.append(button);
    tiles.push({ button, cell });
  }
}

document.querySelector('#reset').addEventListener('click', () => resetBoard());
for (const button of document.querySelectorAll('[data-example]')) {
  button.addEventListener('click', () => {
    const example = exampleMoves[button.dataset.example];
    resetBoard(example);
    setFeedback('示例已标记', '依次点选标记为 A、B 的两格。');
    const firstTile = tiles.find(({ cell }) => sameCell(cell, example[0])).button;
    const { top, bottom } = firstTile.getBoundingClientRect();
    if (top < 0 || bottom > window.innerHeight) {
      firstTile.scrollIntoView({ block: 'center' });
    }
    firstTile.focus({ preventScroll: true });
  });
}

render();

function resetBoard(example = []) {
  clearTimeout(timer);
  timer = null;
  board = createBoard();
  selected = null;
  hints = example;
  setFeedback('等待选择', '选任意相邻两格，也可以用「试两种交换」开始。');
  render();
}

function pick(cell) {
  if (timer !== null) return;
  if (board[cell.row][cell.column] === 0) {
    setFeedback('这里是空格', '请选择有颜色的方块。');
    return;
  }

  if (!selected) {
    selected = cell;
    setFeedback('已选一格', '再点一格上下左右相邻的方块。');
    render();
    return;
  }

  if (sameCell(selected, cell)) {
    selected = null;
    setFeedback('已取消选择', '可以重新选择两格。');
    render();
    return;
  }

  const first = selected;
  const result = attemptSwap(board, first, cell);
  selected = null;
  hints = [];

  if (result.outcome === 'non-adjacent') {
    selected = cell;
    setFeedback('两格不相邻', '已选中新格。请再选它上、下、左、右的一格。');
    render();
    return;
  }

  if (result.outcome === 'blocked') {
    setFeedback('两格颜色相同', '请选择不同颜色的相邻方块。');
    render();
    return;
  }

  const matched = result.outcome === 'clear';
  const affected = matched ? result.cleared : [first, cell];
  render(result.swapped, affected, result.outcome);
  setFeedback(
    matched ? '检测到三连' : '试换后没有三连',
    matched ? '标记本次匹配的格子。' : '两格即将恢复原位。',
    result.outcome,
  );

  timer = setTimeout(() => {
    board = result.board;
    timer = null;
    render();
    setFeedback(
      matched ? `消除了 ${result.cleared.length} 格` : '交换已回退',
      matched ? '匹配格已清空，可以继续选格或重置棋盘。' : '棋盘已恢复到交换前的状态。',
      result.outcome,
    );
  }, reducedMotion.matches ? 0 : 530);
}

function setFeedback(title, detail, tone = 'ready') {
  feedback.dataset.tone = tone;
  feedbackTitle.textContent = title;
  feedbackDetail.textContent = detail;
}

function render(next = board, affected = [], effect = '') {
  for (const { button, cell } of tiles) {
    const { row, column } = cell;
    const color = next[row][column];
    button.dataset.color = color;
    button.setAttribute('aria-pressed', String(Boolean(sameCell(cell, selected))));

    const hint = hints.findIndex(candidate => sameCell(cell, candidate));
    const hintLabel = hint === 0 ? 'A' : 'B';
    const label = `第 ${row + 1} 行第 ${column + 1} 列 · ${colors[color]}`;
    button.setAttribute('aria-label', hint >= 0 ? `${label} · 示例 ${hintLabel}` : label);
    if (hint >= 0) button.dataset.hint = hintLabel;
    else delete button.dataset.hint;

    if (affected.some(candidate => sameCell(cell, candidate))) button.dataset.effect = effect;
    else delete button.dataset.effect;
  }
}

function moveFocus(event, { row, column }) {
  const steps = { ArrowUp: [-1, 0], ArrowDown: [1, 0], ArrowLeft: [0, -1], ArrowRight: [0, 1] };
  const step = steps[event.key];
  if (!step) return;
  event.preventDefault();
  const nextRow = row + step[0];
  const nextColumn = column + step[1];
  if (board[nextRow]?.[nextColumn] !== undefined) {
    tiles[nextRow * board[0].length + nextColumn].button.focus();
  }
}
