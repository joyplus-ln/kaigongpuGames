export function createBoard() {
  return [
    [4, 2, 5, 3, 4, 1],
    [2, 1, 2, 4, 5, 2],
    [3, 2, 4, 5, 1, 3],
    [5, 4, 1, 2, 3, 4],
    [1, 3, 5, 1, 4, 5],
    [2, 5, 3, 4, 2, 1],
  ];
}

export const exampleMoves = {
  clear: [{ row: 0, column: 1 }, { row: 1, column: 1 }],
  rollback: [{ row: 0, column: 3 }, { row: 0, column: 4 }],
};

export function attemptSwap(board, first, second) {
  const firstColor = board[first.row]?.[first.column];
  const secondColor = board[second.row]?.[second.column];
  const distance = Math.abs(first.row - second.row) + Math.abs(first.column - second.column);

  if (distance !== 1 || firstColor === undefined || secondColor === undefined) {
    return { outcome: 'non-adjacent', board, cleared: [] };
  }

  if (firstColor === 0 || secondColor === 0 || firstColor === secondColor) {
    return { outcome: 'blocked', board, cleared: [] };
  }

  const swapping = board.map(row => [...row]);
  swapping[first.row][first.column] = secondColor;
  swapping[second.row][second.column] = firstColor;

  // 只扫描交换涉及的两个位置，旧匹配不会触发本次清除。
  const width = board[0].length;
  const matches = new Set();
  for (const cell of [first, second]) {
    markRun(swapping, cell, 0, 1, width, matches);
    markRun(swapping, cell, 1, 0, width, matches);
  }

  if (matches.size === 0) {
    return { outcome: 'rollback', board, swapped: swapping, cleared: [] };
  }

  const cleared = [...matches].map(index => ({
    row: Math.floor(index / width),
    column: index % width,
  }));
  const result = swapping.map(row => [...row]);
  for (const cell of cleared) {
    result[cell.row][cell.column] = 0;
  }

  return { outcome: 'clear', board: result, swapped: swapping, cleared };
}

function markRun(board, { row, column }, rowStep, columnStep, width, matches) {
  const color = board[row][column];
  const colorAt = offset => board[row + offset * rowStep]?.[column + offset * columnStep];
  let start = 0;
  let end = 0;

  while (colorAt(start - 1) === color) start--;
  while (colorAt(end + 1) === color) end++;
  if (end - start + 1 < 3) return;

  for (let offset = start; offset <= end; offset++) {
    matches.add((row + offset * rowStep) * width + column + offset * columnStep);
  }
}
