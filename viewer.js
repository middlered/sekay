const hunks = [...document.querySelectorAll(".hunk")];
const previous = document.querySelector("#prev");
const next = document.querySelector("#next");
function position() {
  let current = -1;
  for (let i = 0; i < hunks.length; i++) {
    if (hunks[i].getBoundingClientRect().top <= 90) current = i;
  }
  return current;
}
function update() {
  const current = position();
  previous.disabled = current <= 0;
  next.disabled = current >= hunks.length - 1;
}
if (previous && next) {
  for (const [button, step] of [[previous,-1],[next,1]]) {
    button.onclick = () => {
      const target = hunks[position()+step];
      if (target) location.hash = target.id;
    };
  }
  window.addEventListener("scroll",update,{passive:true});
  update();
}
const search = document.querySelector("input[type=search]");
if (search) search.oninput = () => {
  const term = search.value.trim().toLowerCase();
  for (const entry of document.querySelectorAll(".entry")) {
    entry.hidden = !entry.textContent.toLowerCase().includes(term);
    entry.style.display = entry.hidden ? "none" : "";
  }
  document.querySelector("details").open = Boolean(term);
};
function revealLine() {
  const target = document.getElementById(location.hash.slice(1));
  if (!target) return;
  const block = target.closest("details.change");
  if (block && !block.open) {
    block.open = true;
    target.scrollIntoView({block:"start"});
  }
}
window.addEventListener("hashchange", revealLine);
revealLine();
if (search) search.addEventListener("input", () => {
  const term = search.value.trim().toLowerCase();
  for (const item of document.querySelectorAll(".report li,.report tbody tr")) {
    const group = item.closest("details")?.querySelector("summary")?.textContent || "";
    item.hidden = !(item.textContent + " " + group).toLowerCase().includes(term);
  }
  for (const group of document.querySelectorAll(".report details")) {
    group.hidden = !group.querySelector("li:not([hidden])");
    group.open = Boolean(term) && !group.hidden;
  }
});
