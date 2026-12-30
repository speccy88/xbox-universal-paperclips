import {test} from 'node:test'
import assert from 'node:assert/strict'
import {newBoard,rotate,inspect,hint} from '../dist/circuit.js'

test('Clockwise turns wrap west to north and preserve the wiring',()=>{
 assert.deepEqual([1,2,4,8].map(rotate),[2,4,8,1])
 for(let i=1;i<=15;i++)assert.equal(rotate(rotate(rotate(rotate(i)))),i)
})
test('Only matching ports carry power, with no row wrapping or diagonal jumps',()=>{
 assert.deepEqual(inspect([6,12,9,3]),{powered:[false,false,false,false],solved:false})
 assert.deepEqual(inspect([10,10,10,10]),{powered:[true,true,false,false],solved:false})
 assert.deepEqual(inspect([10,5,10,3]),{powered:[true,false,false,false],solved:false})
 assert.deepEqual(inspect([10,12,10,9]),{powered:[true,true,true,true],solved:false})
 assert.deepEqual(inspect([14,12,3,11]),{powered:[true,true,true,true],solved:true})
 assert.deepEqual(inspect([10,13,5,3]),{powered:[true,true,false,true],solved:true})
})

function solve(level,board){
 let turns=0
 while(!inspect(board).solved){
  assert.ok(turns++<board.length*3,'hints converge')
  const snapshot=board.slice(),i=hint(level,board)
  assert.deepEqual(snapshot,board)
  assert.ok(Number.isInteger(i)&&i>=0&&i<board.length)
  board[i]=rotate(board[i])
 }
 assert.equal(hint(level,board),-1)
 return turns
}
test('All seven layouts are independent and take progressively more turns',()=>{
 const expected=[2,5,8,11,14,17,21]
 for(const [level,minimum] of expected.entries()){
  const board=newBoard(level),copy=board.slice()
  assert.equal(board.length,[9,9,16,16,25,25,25][level])
  assert.ok(board.every(mask=>Number.isInteger(mask)&&mask>=1&&mask<=15))
  assert.ok(inspect(board).powered[0])
  assert.equal(solve(level,board),minimum)
  assert.deepEqual(newBoard(level),copy)
 }
 assert.throws(()=>newBoard(7),RangeError)
 assert.equal(hint(6,newBoard(0)),-1)
})
test('Hints can recover after the player turns any tile or scrambles the board',()=>{
 for(let level=0;level<7;level++){
  const initial=newBoard(level)
  for(let i=0;i<initial.length;i++){
   const board=initial.slice()
   board[i]=rotate(board[i])
   solve(level,board)
  }
  for(let seed=0;seed<7;seed++){
   const scrambled=initial.map((mask,j)=>{
    for(let k=0;k<((seed*13+j*7)%4);k++)mask=rotate(mask)
    return mask
   })
   solve(level,scrambled)
  }
 }
})
