(() => {
 const [before,hunks]=JSON.parse(document.querySelector("#patch").textContent);
 const panel=document.querySelector(".split");
 const el=(tag,cls,text)=>{const n=document.createElement(tag);n.className=cls;if(text!==undefined)n.textContent=text;return n;};
 function cell(side,n,text,kind,range){
   const c=el("div","cell "+kind);if(!n)return c;
   c.id=side+n;const a=el("a","",n);a.href="#"+c.id;const code=el("code","");
   if(range){const [i,j]=range;code.append(text.slice(0,i),el("mark","",text.slice(i,j)),text.slice(j));}else code.textContent=text;
   c.append(a,code);return c;
 }
 let l=1,r=1;
 function gap(end){
   const count=end-l;if(!count)return;
   const start=l,startR=r;
   const d=el("details","context");d.append(el("summary","",`Show ${count} unchanged lines`));
   d.addEventListener("toggle",()=>{if(!d.open||d.children.length>1)return;const p=el("div","pair");for(const n of [start,startR]){const c=el("div","cell");c.append(el("pre","",Array.from({length:count},(_,i)=>n+i).join("\n")),el("code","",before.slice(start-1,end-1).join("\n")));p.append(c);}d.append(p);});
   panel.append(d);l+=count;r+=count;
 }
 for(const [index,[start,startR,label,rows]] of hunks.entries()){
   gap(start);r=startR;const block=el("details","change");block.open=true;
   const head=el("summary","hunk",label);head.id="H"+(index+1);block.append(head);
   let left=[],right=[];
   function flush(){
     for(let i=0;i<Math.max(left.length,right.length);i++){
       const a=left[i],b=right[i];let ar=null,br=null;
       if(a&&b){let s=0,e=0;const x=a[1],y=b[1],m=Math.min(x.length,y.length);
         while(s<m&&x[s]===y[s])s++;while(e<m-s&&x[x.length-1-e]===y[y.length-1-e])e++;
         ar=[s,x.length-e];br=[s,y.length-e];}
       const p=el("div","pair");p.append(a?cell("L",...a,"minus",ar):el("div","cell blank"),b?cell("R",...b,"plus",br):el("div","cell blank"));block.append(p);
     }left=[];right=[];
   }
   for(const row of rows){const text=row.slice(1);if(row[0]==="-")left.push([l++,text]);else if(row[0]==="+")right.push([r++,text]);else{flush();const p=el("div","pair");p.append(cell("L",l++,text,""),cell("R",r++,text,""));block.append(p);}}
   flush();panel.append(block);
 }
 gap(before.length+1);
})();
