// Initial port masks, stored row by row. Input is west of tile 0, output
// is east of the last tile. Branches can terminate without reaching a load.
const layouts=[
 [ // 2 turns
  10,  5, 12,
  11,  6, 10,
  14,  9,  3
 ],
 [ // 5 turns
  12,  3,  6,
   9,  7,  5,
   3, 11,  3
 ],
 [ // 8 turns
  10,  6, 10,  5,
  13, 10, 11, 14,
  13,  9, 11,  9,
  12,  5,  5, 10
 ],
 [ // 11 turns
  12,  3, 13,  3,
  10,  5,  3, 13,
   9,  9,  3,  9,
   9, 12,  5,  9
 ],
 [ // 14 turns
  10, 10,  3,  3,  6,
  12, 12, 12, 10, 10,
   7,  3, 10, 12,  7,
   6,  5, 10,  6, 12,
   7, 10,  3, 14, 10
 ],
 [ // 17 turns
  12, 13,  5, 10,  9,
   5,  3,  6, 11,  5,
   5,  3, 12,  6, 11,
   9,  6,  3, 12,  9,
   6,  5, 13,  5,  5
 ],
 [ // 21 turns
  10, 10,  9,  3,  3,
   9, 11, 12, 10,  5,
   6,  9,  6, 12,  5,
  13,  9,  5,  9, 13,
   6,  5, 12,  6,  5
 ]
]

export function newBoard(level){
 if(!Number.isInteger(level)||!layouts[level])throw new RangeError('Invalid circuit level')
 return layouts[level].slice()
}

// Clockwise from the top, ports use N = 1, E = 2, S = 4 and W = 8.
export function rotate(mask){
 return ((mask<<1)&15)|(mask>>3)
}
function adjacent(i,port,n){
 if(port===1)return i>=n?i-n:-1
 if(port===2)return i%n<n-1?i+1:-1
 if(port===4)return i+n<n*n?i+n:-1
 return i%n?i-1:-1
}
const ports=[1,2,4,8]
const opposite=p=>rotate(rotate(p))

export function inspect(board){
 const n=Math.sqrt(board.length)
 const powered=board.map(()=>false)
 const queue=[]
 if(board[0]&8){queue.push(0);powered[0]=true}
 for(const i of queue){
  for(const port of ports){
   if(!(board[i]&port))continue
   const next=adjacent(i,port,n)
   if(next<0||powered[next]||!(board[next]&opposite(port)))continue
   powered[next]=true
   queue.push(next)
  }
 }
 return {powered,solved:powered.at(-1)&&!!(board.at(-1)&2)}
}

// Search simple paths in the current orientation. Each path costs the fewest
// clockwise turns needed to connect its port pairs. The first turn on a
// minimum-cost path reduces the number of moves left, even after a detour.
export function hint(level,board){
 if(!Number.isInteger(level)||!layouts[level]||board?.length!==layouts[level].length)return -1
 const n=Math.sqrt(board.length),last=board.length-1
 let best=Infinity,pick=-1
 const used=[]
 function visit(i,entry,cost,first){
  used[i]=true
  for(const exit of ports){
   if(exit===entry)continue
   const next=adjacent(i,exit,n)
   if(i===last ? exit!==2 : next<0||used[next])continue
   const pair=entry|exit
   let mask=board[i],turns=0
   while(turns<4&&(mask&pair)!==pair){mask=rotate(mask);turns++}
   if(turns===4||cost+turns>=best)continue
   const tile=first<0&&turns?i:first
   if(i===last){best=cost+turns;pick=tile}
   else visit(next,opposite(exit),cost+turns,tile)
  }
  used[i]=false
 }
 visit(0,8,0,-1)
 return pick
}
